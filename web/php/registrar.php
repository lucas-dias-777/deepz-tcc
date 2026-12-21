<?php
session_start();
require_once "config.php";

function responder($sucesso, $mensagem) {
    header('Content-Type: application/json');
    echo json_encode(['sucesso' => $sucesso, 'mensagem' => $mensagem]);
    exit;
}

if ($_SERVER['REQUEST_METHOD'] !== 'POST') {
    responder(false, "Acesso inválido.");
}

// -------------------------------------------------------
// FUNÇÕES DE SANITIZAÇÃO
// -------------------------------------------------------

function limpar_texto($texto) {
    return htmlspecialchars(strip_tags(trim($texto)));
}

function validar_cpf_formato($cpf) {
    $cpf = preg_replace('/[^0-9]/', '', $cpf);
    return strlen($cpf) === 11 ? $cpf : false;
}

function limpar_telefone($tel) {
    // Remove tudo que não for número (inclusive parênteses e pontos da máscara)
    return preg_replace('/[^0-9]/', '', $tel);
}

// -------------------------------------------------------
// PASSO 1: VALIDA OS DADOS PRINCIPAIS
// -------------------------------------------------------

$tipo_usuario = limpar_texto($_POST['tipo_usuario'] ?? '');
$tipos_validos = ['cliente', 'motorista'];
if (!in_array($tipo_usuario, $tipos_validos)) {
    responder(false, "Tipo de usuário inválido.");
}

$email = filter_input(INPUT_POST, 'email', FILTER_SANITIZE_EMAIL);
if (!filter_var($email, FILTER_VALIDATE_EMAIL)) {
    responder(false, "E-mail inválido. Verifique e tente novamente.");
}

$senha_pura = $_POST['senha'] ?? '';
if (strlen($senha_pura) < 6) {
    responder(false, "A senha deve ter pelo menos 6 caracteres.");
}

// -------------------------------------------------------
// PASSO 2: VALIDA OS DADOS ESPECÍFICOS DE CADA TIPO
// -------------------------------------------------------

$nome      = '';
$cpf       = '';
$telefone  = '';
$data_nasc = '';

if ($tipo_usuario === 'cliente') {

    $nome      = limpar_texto($_POST['nome_completo'] ?? '');
    $cpf       = validar_cpf_formato($_POST['cpf'] ?? '');
    $telefone  = limpar_telefone($_POST['telefone'] ?? '');
    $data_nasc = limpar_texto($_POST['data_nasc'] ?? '');

    if (empty($nome)) responder(false, "Nome inválido.");
    if (!$cpf)        responder(false, "CPF inválido. Digite exatamente 11 números.");

} elseif ($tipo_usuario === 'motorista') {

    $nome           = limpar_texto($_POST['nome_completo'] ?? '');
    $cpf            = validar_cpf_formato($_POST['cpf'] ?? '');
    $telefone       = limpar_telefone($_POST['telefone'] ?? '');
    $data_nasc      = limpar_texto($_POST['data_nascimento'] ?? '');
    $rg_numero      = preg_replace('/[^0-9]/', '', $_POST['rg_numero'] ?? '');
    $cnh_numero     = limpar_texto($_POST['cnh_numero'] ?? '');
    // Categoria vem como array de checkboxes — junta com vírgula (ex: 'A,B,D')
    $cats = $_POST['cnh_categoria'] ?? [];
    $cats_limpas = array_map('strip_tags', $cats);
    $cnh_categoria = implode(',', $cats_limpas);
    $cnh_validade   = limpar_texto($_POST['cnh_validade'] ?? '');
    $exame_validade = limpar_texto($_POST['exame_toxico_validade'] ?? '');

    if (empty($nome)) responder(false, "Nome inválido.");
    if (!$cpf)        responder(false, "CPF inválido. Digite exatamente 11 números.");

} // fim do passo 2

// -------------------------------------------------------
// PASSO 3: VERIFICA SE O EMAIL JÁ ESTÁ CADASTRADO
// -------------------------------------------------------

$sqlVerifica  = "SELECT id_usuario FROM usuarios WHERE email = ?";
$stmtVerifica = sqlsrv_query($conn, $sqlVerifica, array($email));
if (sqlsrv_fetch_array($stmtVerifica, SQLSRV_FETCH_ASSOC)) {
    responder(false, "Este e-mail já está cadastrado. <a href='../login.html'>Faça login</a>");
}

// -------------------------------------------------------
// PASSO 4: SALVA O USUÁRIO NO BANCO
// -------------------------------------------------------

$senha_cripto = password_hash($senha_pura, PASSWORD_DEFAULT);

$sqlUser = "INSERT INTO usuarios (email, senha, tipo_usuario, status_cadastro)
            VALUES (?, ?, ?, 'basico');
            SELECT SCOPE_IDENTITY() AS id;";

$resUser = sqlsrv_query($conn, $sqlUser, array($email, $senha_cripto, $tipo_usuario));

if ($resUser === false) {
    responder(false, "Erro ao cadastrar. Tente novamente.");
}

sqlsrv_next_result($resUser);
$row       = sqlsrv_fetch_array($resUser, SQLSRV_FETCH_ASSOC);
$id_gerado = $row['id'];

// -------------------------------------------------------
// PASSO 5: SALVA OS DADOS ESPECÍFICOS DO TIPO
// -------------------------------------------------------

if ($tipo_usuario === "cliente") {

    $sql = "INSERT INTO clientes (id_cliente, nome_completo, cpf, data_nascimento, telefone)
            VALUES (?, ?, ?, ?, ?)";
    sqlsrv_query($conn, $sql, array($id_gerado, $nome, $cpf, $data_nasc, $telefone));

} elseif ($tipo_usuario === "motorista") {

    $diretorio = "../uploads/motoristas/";
    if (!is_dir($diretorio)) mkdir($diretorio, 0755, true);

    $foto_rosto = "";
    if (isset($_FILES['foto_rosto']) && $_FILES['foto_rosto']['error'] == 0) {
        $extensoes_permitidas = ['jpg', 'jpeg', 'png'];
        $ext = strtolower(pathinfo($_FILES['foto_rosto']['name'], PATHINFO_EXTENSION));
        if (in_array($ext, $extensoes_permitidas)) {
            $nome_arq = "rosto_" . $id_gerado . "." . $ext;
            move_uploaded_file($_FILES['foto_rosto']['tmp_name'], $diretorio . $nome_arq);
            $foto_rosto = $diretorio . $nome_arq;
        }
    }

    $foto_cnh = "";
    if (isset($_FILES['foto_cnh']) && $_FILES['foto_cnh']['error'] == 0) {
        $extensoes_permitidas = ['jpg', 'jpeg', 'png'];
        $ext = strtolower(pathinfo($_FILES['foto_cnh']['name'], PATHINFO_EXTENSION));
        if (in_array($ext, $extensoes_permitidas)) {
            $nome_arq = "cnh_" . $id_gerado . "." . $ext;
            move_uploaded_file($_FILES['foto_cnh']['tmp_name'], $diretorio . $nome_arq);
            $foto_cnh = $diretorio . $nome_arq;
        }
    }

    $sql = "INSERT INTO motoristas (id_motorista, nome_completo, cpf, rg_numero, data_nascimento, telefone, cnh_numero, cnh_categoria, cnh_validade, foto_rosto_url, foto_cnh_url, exame_toxico_validade)
            VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";
    sqlsrv_query($conn, $sql, array(
        $id_gerado, $nome, $cpf, $rg_numero, $data_nasc, $telefone,
        $cnh_numero, $cnh_categoria, $cnh_validade, $foto_rosto, $foto_cnh, $exame_validade
    ));

} // fim do passo 5

// -------------------------------------------------------
// LOGIN AUTOMÁTICO
// -------------------------------------------------------

$_SESSION['logado']     = true;
$_SESSION['usuario_id'] = $id_gerado;
$_SESSION['usuario']    = $email;
$_SESSION['tipo']       = $tipo_usuario;
$_SESSION['nome']       = $nome;

responder(true, "Conta criada com sucesso! Entrando...");
?>