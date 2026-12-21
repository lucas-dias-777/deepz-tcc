<?php
session_start();
require_once 'config.php';

if ($_SERVER["REQUEST_METHOD"] == "POST") {

    // Sanitiza o nome: remove tags HTML e espaços extras
    $nome = htmlspecialchars(strip_tags(trim($_POST['nome'] ?? '')));

    // Valida o email
    $email = filter_input(INPUT_POST, 'email', FILTER_VALIDATE_EMAIL);

    // Sanitiza a mensagem: remove tags e caracteres perigosos
    $mensagem = htmlspecialchars(strip_tags(trim($_POST['mensagem'] ?? '')));

    // Verifica se todos os campos são válidos
    if (empty($nome) || !$email || empty($mensagem)) {
        http_response_code(400);
        echo json_encode(["erro" => "Dados inválidos. Preencha todos os campos corretamente."]);
        exit;
    }

    // Limita o tamanho para não aceitar textos gigantes
    if (strlen($nome) > 100 || strlen($mensagem) > 2000) {
        http_response_code(400);
        echo json_encode(["erro" => "Texto muito longo."]);
        exit;
    }

    // Se o usuário estiver logado, pega o ID dele, senão fica NULL
    $id_usuario = $_SESSION['usuario_id'] ?? null;

    $sql = "INSERT INTO mensagens_contato (nome, email, mensagem, id_usuario) VALUES (?, ?, ?, ?)";
    $params = array($nome, $email, $mensagem, $id_usuario);
    $stmt = sqlsrv_query($conn, $sql, $params);

    if ($stmt === false) {
        http_response_code(500);
        echo json_encode(["erro" => "Falha ao registrar mensagem"]);
    } else {
        echo json_encode(["sucesso" => true]);
    }
}
?>
