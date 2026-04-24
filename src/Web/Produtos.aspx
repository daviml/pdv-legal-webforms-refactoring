<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Produtos.aspx.cs" Inherits="WebFormsRefactoring.Web.Produtos" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Consulta de Produtos Sênior</title>
    <style>
        /* Estilização básica para melhor UX */
        body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; padding: 20px; background-color: #f9f9f9; }
        .grid-container { background: #fff; padding: 20px; border-radius: 8px; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }
        .grid-estilizada { width: 100%; border-collapse: collapse; margin-top: 15px; }
        .grid-estilizada th { background-color: #0078D7; color: white; padding: 10px; text-align: left; }
        .grid-estilizada td { padding: 8px; border-bottom: 1px solid #ddd; }
        .grid-estilizada tr:hover { background-color: #f1f1f1; }
        .erro-msg { color: #d9534f; background-color: #fdf7f7; padding: 10px; border: 1px solid #d9534f; border-radius: 4px; display: inline-block; margin-bottom: 15px; }
        .paginacao { margin-top: 15px; }
        .paginacao a, .paginacao span { padding: 5px 10px; border: 1px solid #ccc; margin-right: 5px; text-decoration: none; border-radius: 3px; color: #333; }
        .paginacao span { background-color: #0078D7; color: white; border-color: #0078D7; font-weight: bold; }
    </style>
</head>
<body>
    <form id="formProdutos" runat="server">
        <div class="grid-container">
            <h2>Catálogo de Produtos</h2>
            
            <asp:Label ID="lblMensagemErro" runat="server" CssClass="erro-msg" Visible="false"></asp:Label>

            <!-- Correção P5 e P8: Retirado o AutoGenerateColumns=true. Utilização de Custom Paging com controle de campos declarativo -->
            <asp:GridView ID="gvProdutos" runat="server" 
                AutoGenerateColumns="false" 
                AllowPaging="true" 
                AllowCustomPaging="true" 
                PageSize="20"
                OnPageIndexChanging="gvProdutos_PageIndexChanging"
                CssClass="grid-estilizada"
                PagerStyle-CssClass="paginacao"
                GridLines="None">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="Código" ItemStyle-Width="10%" />
                    <asp:BoundField DataField="Nome" HeaderText="Nome do Produto" ItemStyle-Width="50%" />
                    <asp:BoundField DataField="Preco" HeaderText="Preço Unitário" DataFormatString="{0:C2}" ItemStyle-Width="20%" />
                    <asp:BoundField DataField="Estoque" HeaderText="Qtd. Estoque" ItemStyle-Width="20%" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
