<?php
// -------------------------------------------------------
// verificar_sessao.php
// Inclua este arquivo no TOPO de qualquer página
// que exige que o usuário esteja logado.
//
// Uso: require_once "verificar_sessao.php";
// -------------------------------------------------------

session_start();

// Se não estiver logado, manda para o login
if (!isset($_SESSION['logado']) || $_SESSION['logado'] !== true) {
    header("Location: ../login.html?erro=nao_logado");
    exit;
}

// Variáveis prontas para usar em qualquer página que incluir este arquivo
$usuario_id   = $_SESSION['usuario_id'];
$usuario_email = $_SESSION['usuario'];
$usuario_tipo  = $_SESSION['tipo'];
?>
