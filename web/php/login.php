<?php
// Este arquivo agora redireciona para a página de login correta.
// O login de verdade é feito pelo valida_login.php
session_start();

// Se já estiver logado, manda direto para o sistema
if (isset($_SESSION['logado']) && $_SESSION['logado'] === true) {
    header("Location: index.php");
    exit;
}

// Caso contrário, manda para a tela de login
header("Location: ../login.html");
exit;
?>
