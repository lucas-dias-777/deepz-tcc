<?php
// Configuracao de exemplo. Copie para config.local.php e preencha com os dados do seu SQL Server.
// Nunca publique credenciais reais no repositorio.
$serverName = getenv('DB_SERVER') ?: 'localhost\\SQLEXPRESS';
$connectionInfo = array(
    'Database' => getenv('DB_NAME') ?: 'deepz',
    'UID' => getenv('DB_USER') ?: 'seu_usuario',
    'PWD' => getenv('DB_PASSWORD') ?: 'sua_senha',
    'CharacterSet' => 'UTF-8'
);
$conn = sqlsrv_connect($serverName, $connectionInfo);
if (!$conn) { die('Erro de conexao com o banco de dados.'); }
?>
