<?php
session_start();

if (!isset($_SESSION['logado']) || $_SESSION['logado'] !== true || $_SESSION['tipo'] !== 'motorista') {
    header("Location: ../login.html?erro=nao_autorizado");
    exit;
}

require_once "config.php";

$id_motorista_logado = $_SESSION['usuario_id'];
$nome_motorista      = $_SESSION['nome'] ?? 'Motorista';

$servicos = [];
$sql = "SELECT id_pedido, origem, destino, local_retirada, valor_total, data_agendada, status_pedido 
        FROM pedidos_frete 
        WHERE id_motorista = ? 
        ORDER BY data_agendada DESC";

$res = sqlsrv_query($conn, $sql, array($id_motorista_logado));

if ($res !== false) {
    while ($row = sqlsrv_fetch_array($res, SQLSRV_FETCH_ASSOC)) {
        $servicos[] = $row;
    }
}

$total_corridas = count($servicos);
$soma_ganhos    = array_sum(array_column($servicos, 'valor_total'));
?>
<!DOCTYPE html>
<html lang="pt-BR">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Deepz - Relatórios</title>
    <link rel="stylesheet" href="../css/relatorios.css">
</head>
<body>
<div class="container">

    <div class="relatorio-header">
        <h1>Meus <span>Fretes</span></h1>
        <a href="gerar_relatorio.php" target="_blank" class="btn-pdf">⬇ Baixar PDF</a>
    </div>
    <div class="divider"></div>

    <div class="resumo-grid">
        <div class="resumo-card">
            <div class="label">Total de Pedidos</div>
            <div class="valor"><?= (int)$total_corridas ?></div>
        </div>
        <div class="resumo-card">
            <div class="label">Ganhos Acumulados</div>
            <div class="valor laranja">R$ <?= number_format($soma_ganhos, 2, ',', '.') ?></div>
        </div>
    </div>

    <div class="tabela-wrapper">
        <table>
            <thead>
                <tr>
                    <th>#</th>
                    <th>Data</th>
                    <th>Origem</th>
                    <th>Destino</th>
                    <th>Local</th>
                    <th>Status</th>
                    <th>Valor</th>
                </tr>
            </thead>
            <tbody>
                <?php if ($total_corridas > 0): ?>
                    <?php foreach ($servicos as $s): ?>
                        <?php
                            $status = htmlspecialchars($s['status_pedido'] ?? '---');
                            $badge_class = match(strtolower($status)) {
                                'concluido', 'concluído' => 'concluido',
                                'cancelado', 'cancelado' => 'cancelado',
                                default => 'pendente'
                            };
                            $data = $s['data_agendada'] instanceof DateTime
                                ? $s['data_agendada']->format('d/m/Y')
                                : '---';
                        ?>
                        <tr>
                            <td>#<?= htmlspecialchars($s['id_pedido']) ?></td>
                            <td><?= $data ?></td>
                            <td><?= htmlspecialchars($s['origem']) ?></td>
                            <td><?= htmlspecialchars($s['destino']) ?></td>
                            <td><?= htmlspecialchars($s['local_retirada'] ?? '---') ?></td>
                            <td><span class="badge <?= $badge_class ?>"><?= $status ?></span></td>
                            <td class="td-valor">R$ <?= number_format($s['valor_total'], 2, ',', '.') ?></td>
                        </tr>
                    <?php endforeach; ?>
                <?php else: ?>
                    <tr>
                        <td colspan="7" class="sem-dados">Nenhum frete registrado ainda.</td>
                    </tr>
                <?php endif; ?>
            </tbody>
        </table>
    </div>

    <a href="index.php" class="btn-voltar">← Voltar ao Início</a>

</div>
</body>
</html>