# Roteiro de validação
- Compile em Debug e Release. Teste login válido, inválido e usuário inativo.
- Em cada CRUD, cadastre, pesquise, altere, desative e reative. Confira no banco. Teste duplicidade e campos vazios.
- Cadastre produto e confira criação do estoque. Filtre por categoria. Teste bloqueio de desativação de categoria com produto ativo.
- Movimente estoque com entrada e saída, confira histórico; tente saída maior que saldo.
- Venda dois produtos; confira total, itens, saldo e movimentações. Tente venda sem saldo e confirme rollback integral.
- Crie pedido e receba uma vez; tente receber novamente. Confira saldo.
- Cadastre promoção e vincule produto; vincule fornecedor. Promoção não altera preço automaticamente.
- Confira relatório por período, exportação CSV e indicadores. Teste operador sem menu Usuários.
- Capture telas reais, preencha integrantes e publique repositório público. Não publique credenciais reais.
