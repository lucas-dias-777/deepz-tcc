<?php
session_start();
$logado = isset($_SESSION['usuario']);
?>
<!DOCTYPE html>
<html lang="pt-BR">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Deepz - Aplicativo</title>
    <link rel="stylesheet" href="../css/download.css">
</head>
<body>

<!-- NAVBAR -->
<nav class="navbar">
    <div class="logo">Deepz</div>

    <ul class="nav-links">
        <li><a href="index.php#inicio">Início</a></li>
        <li><a href="index.php#servicos">Serviços</a></li>
        <li><a href="index.php#aplicativo">Aplicativo</a></li>
        <li><a href="index.php#contato">Contato</a></li>

        <?php if ($logado && ($_SESSION['tipo'] === "simples" || $_SESSION['tipo'] === "cliente")): ?>
        <li><a href="orcamento.php">Orçamento</a></li>
        <?php endif; ?>

        <?php if ($logado && $_SESSION['tipo'] === "motorista"): ?>
        <li><a href="relatorios.php">Relatórios</a></li>
        <?php endif; ?>

    </ul>

    <?php if ($logado): ?>
      <a href="logout.php" class="btn">Sair</a>
    <?php else: ?>
      <a href="login.html" class="btn">Fazer Login</a>
    <?php endif; ?>
</nav>


<!-- SEÇÃO IGUAL AO HERO DO SITE -->
<section class="apps-hero">
    <div class="overlay"></div>

    <div class="apps-section">
        <h1 class="titulo">Nossos Aplicativos</h1>

        <div class="apps-container">

            <!-- CLIENTES -->
            <div class="card-app cliente">
                <h2>Para Clientes</h2>
                <img src="../img/logo_deepz.jpeg" class="app-icon" alt="Deepz App Cliente">
                <div class="download-buttons">
                    <img src="../img/appstore.png" alt="App Store">
                    <img src="../img/googleplay.png" alt="Google Play">
                </div>
            </div>

            <div class="card-app motorista">
                <h2>Para Motoristas</h2>
                <img src="../img/logo_deepz.jpeg" class="app-icon" alt="Deepz App Motorista">
                <div class="download-buttons">
                    <img src="../img/appstore.png" alt="App Store">
                    <img src="../img/googleplay.png" alt="Google Play">
                </div>
            </div>

        </div>
    </div>
</section>

</body>
</html>
