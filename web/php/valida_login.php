<?php
session_start();
require_once "config.php";

header('Content-Type: application/json');

// Só aceita POST
if ($_SERVER['REQUEST_METHOD'] !== 'POST') {
    echo json_encode(['sucesso' => false]);
    exit;
}

$email_digitado = trim($_POST['email'] ?? '');
$senha_digitada = $_POST['senha'] ?? '';

// Validação básica — não especifica qual campo está errado
if (empty($email_digitado) || empty($senha_digitada) || !filter_var($email_digitado, FILTER_VALIDATE_EMAIL)) {
    echo json_encode(['sucesso' => false]);
    exit;
}

$sql  = "SELECT id_usuario, email, senha, tipo_usuario FROM usuarios WHERE email = ?";
$stmt = sqlsrv_query($conn, $sql, array($email_digitado));

if ($stmt === false) {
    echo json_encode(['sucesso' => false]);
    exit;
}

$usuario = sqlsrv_fetch_array($stmt, SQLSRV_FETCH_ASSOC);

if ($usuario && password_verify($senha_digitada, $usuario['senha'])) {

    $id   = $usuario['id_usuario'];
    $tipo = $usuario['tipo_usuario'];
    $nome = '';

    if ($tipo === 'cliente') {
        $res  = sqlsrv_query($conn, "SELECT nome_completo FROM clientes WHERE id_cliente = ?", array($id));
        $row  = sqlsrv_fetch_array($res, SQLSRV_FETCH_ASSOC);
        $nome = $row['nome_completo'] ?? '';

    } elseif ($tipo === 'motorista') {
        $res  = sqlsrv_query($conn, "SELECT nome_completo FROM motoristas WHERE id_motorista = ?", array($id));
        $row  = sqlsrv_fetch_array($res, SQLSRV_FETCH_ASSOC);
        $nome = $row['nome_completo'] ?? '';
    }

    if (empty($nome)) {
        $nome = explode('@', $usuario['email'])[0];
    }

    $_SESSION['logado']     = true;
    $_SESSION['usuario_id'] = $id;
    $_SESSION['usuario']    = $usuario['email'];
    $_SESSION['tipo']       = $tipo;
    $_SESSION['nome']       = $nome;

    echo json_encode(['sucesso' => true]);
    exit;
}

// Credenciais erradas — mesma resposta genérica, sem dizer se foi email ou senha
echo json_encode(['sucesso' => false]);
?>
