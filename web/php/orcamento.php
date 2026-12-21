<?php
session_start();

if (!isset($_SESSION['logado']) || $_SESSION['logado'] !== true) {
    header("Location: ../login.html?erro=nao_autorizado"); 
    exit;
}

function e($v) {
    return htmlspecialchars($v, ENT_QUOTES, 'UTF-8');
}

$mostrarResultado = false;
$origem = $destino = "";
$distancia = 0;
$total = 0.0;
$erro = "";

if ($_SERVER["REQUEST_METHOD"] == "POST") {
    $origem  = trim($_POST["origem"]  ?? "");
    $destino = trim($_POST["destino"] ?? "");

    if ($origem !== "" && $destino !== "") {
        $distancia = rand(5, 120);
        $base      = 10.00;
        $preco_km  = 2.50;
        $total     = $base + ($distancia * $preco_km);
        $mostrarResultado = true;
    } else {
        $erro = "Preencha origem e destino corretamente.";
    }
}
?>
<!DOCTYPE html>
<html lang="pt-BR">
<head>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width,initial-scale=1" />
    <title>Orçamento - Deepz</title>
    <link rel="stylesheet" href="../css/orcamento.css">
</head>
<body>

<div class="container">
    <h1>Calcular Orçamento</h1>

    <form method="POST" action="orcamento.php" class="form-orcamento">
        <input type="text" name="origem"  placeholder="Endereço de origem"  required value="<?= e($origem)  ?>">
        <input type="text" name="destino" placeholder="Endereço de destino" required value="<?= e($destino) ?>">
        <button type="submit" class="btn-calcular">Calcular Orçamento</button>
    </form>

    <?php if (!empty($erro)): ?>
        <div class="mensagem erro"><?= e($erro) ?></div>
    <?php endif; ?>

    <?php if ($mostrarResultado): ?>
        <div class="resultado">
            <h2>Resultado do Orçamento</h2>
            <p><strong>Origem:</strong> <?= e($origem) ?></p>
            <p><strong>Destino:</strong> <?= e($destino) ?></p>
            <p><strong>Distância estimada:</strong> <?= e($distancia) ?> km</p>
            <h3>Valor Total: R$ <?= number_format($total, 2, ',', '.') ?></h3>
        </div>
    <?php endif; ?>

    <!-- Botão sempre visível, independente de ter feito orçamento ou não -->
    <a href="index.php" class="btn-voltar">← Voltar para a Página Inicial</a>

</div>

</body>
</html>