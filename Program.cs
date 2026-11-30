using Practical_08_Inventory_Management;
using Practical_08_Inventory_Management.Data;
using Practical_08_Inventory_Management.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Reflection;


Database Design:
Database Name: InventoryDB
Table Name: Products
SQL Query:
CREATE DATABASE InventoryDB; GO
USE InventoryDB; GO
CREATE TABĮE Products (
ProductId IT PRIMARY KEY IDETITY(1,1),
Productame VARCHAR(100) OT UĮĮ, Category VARCHAR(50) OT UĮĮ, Price DECIMAĮ(10,2) OT UĮĮ,
Quantity IT OT UĮĮ
); GO
Source: Models / Product.cs Code:
namespace Practical_08_Inventory_Management.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Productame { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
FACULTY OF ENGINEERING AND TECHNOLOGY
Department of Computer Science and Engineering
01CE1523 - .NET Technologies
Praveen (92400120314) BATCH: A | 43
Source: Data / InventoryRepository.cs Code:
using Practical_08_Inventory_Management.Models; using System;
using System.Collections.Generic; using System.Configuration;
using System.Data.SqlClient;
namespace Practical_08_Inventory_Management.Data
{
    public class InventoryRepository
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["InventoryDB"].ConnectionString;
        public Įist<Product> GetAllProducts()
        {
            Įist<Product> products = new Įist<Product>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SEĮECT * FROM Products";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Product product = new Product
                            {
                                ProductId = Convert.ToInt32(reader["ProductId"]),
                                Productame = reader["Productame"].ToString(),
                                Category = reader["Category"].ToString(),
                                Price = Convert.ToDecimal(reader["Price"]),
                                Quantity = Convert.ToInt32(reader["Quantity"])
                            };
                            products.Add(product);
                        }
                    }
                }
            }
            return products;
        }
        public void AddProduct(Product product)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                FACULTY OF ENGINEERING AND TECHNOLOGY
                Department of Computer Science and Engineering
            01CE1523 - .NET Technologies
            Praveen(92400120314) BATCH: A | 44
            string query = @"ISERT ITO Products (Productame, Category, Price, Quantity) VAĮUES
(@Productame, @Category, @Price, @Quantity)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Productame", product.Productame); command.Parameters.AddWithValue("@Category", product.Category); command.Parameters.AddWithValue("@Price", product.Price); command.Parameters.AddWithValue("@Quantity", product.Quantity);
                    connection.Open(); command.ExecuteonQuery();
                }
            }
        }
        public void UpdateProduct(Product product)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Products
SET Productame = @Productame, Category = @Category,
Price = @Price, Quantity = @Quantity
WHERE ProductId = @ProductId";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductId", product.ProductId); command.Parameters.AddWithValue("@Productame", product.Productame); command.Parameters.AddWithValue("@Category", product.Category); command.Parameters.AddWithValue("@Price", product.Price); command.Parameters.AddWithValue("@Quantity", product.Quantity);
                    connection.Open(); command.ExecuteonQuery();
                }
            }
        }
        public void DeleteProduct(int productId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "DEĮETE FROM Products WHERE ProductId = @ProductId";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductId", productId);
                    FACULTY OF ENGINEERING AND TECHNOLOGY
                    Department of Computer Science and Engineering
                01CE1523 - .NET Technologies
                Praveen(92400120314) BATCH: A | 45
                connection.Open(); command.ExecuteonQuery();
                }
            }
        }
    }
}
Source: Inventory.aspx Code:
<%@ Page Įanguage = "C" AutoEventWireup="true" CodeBehind="Inventory.aspx.cs" Inherits="Practical_08_Inventory_Management.Inventory" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<title></title>
</head>
<body>
<form id="form1" runat="server">
<asp:HiddenField ID = "hfProductId" runat="server" />
<div>
<h3>Add ew Product</h3>
<table>
<tr>
<td>Product ame:</ td >
< td >
< asp:TextBox ID = "txtProductame" runat="server"></asp:TextBox >
</ td >
</ tr >
< tr >
< td > Category:</ td >
< td >
< asp:TextBox ID = "txtCategory" runat="server"></asp:TextBox >
</ td >
</ tr >
< tr >
< td > Price:</ td >
< td >
< asp:TextBox ID = "txtPrice" runat="server"></asp:TextBox >
</ td >
</ tr >
< tr >
< td > Quantity:</ td >
< td >
< asp:TextBox ID = "txtQuantity" runat="server"></asp:TextBox >
FACULTY OF ENGINEERING AND TECHNOLOGY
Department of Computer Science and Engineering
01CE1523 - .NET Technologies
Praveen (92400120314) BATCH: A | 46
</ td >
</ tr >
< tr >
< td colspan = "2" >
< asp:Button
ID = "btnAddProduct" runat="server" Text="Add Product"
OnClick="btnAddProduct_Click" />
</td>
</tr>
</table>
<br />
<div>
<h2>Inventory Management System</h2>
<asp:GridView
ID = "GridViewProducts" runat="server" AutoGenerateColumns="true" DataKeyames="ProductId"
OnSelectedIndexChanged="GridViewProducts_SelectedIndexChanged" BorderWidth="1"
CellPadding="8" OnRowDeleting="GridViewProducts_RowDeleting">
</div>
</div>
</form>
</body>
</html>
<Columns>
<asp:CommandField ShowSelectButton = "true" SelectText="Edit" />
<asp:CommandField ShowDeleteButton = "true" DeleteText="Delete" />
</Columns>
</asp:GridView >
FACULTY OF ENGINEERING AND TECHNOLOGY
Department of Computer Science and Engineering
01CE1523 - .NET Technologies
Praveen (92400120314) BATCH: A | 47
Source: Inventory.aspx.cs Code:
using Practical_08_Inventory_Management.Data; using Practical_08_Inventory_Management.Models; using System;
using System.Web.UI.WebControls;
namespace Practical_08_Inventory_Management
{
    public partial class Inventory : System.Web.UI.Page
    {
        protected void Page_Įoad(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ĮoadProducts();
            }
        }
        private void ĮoadProducts()
        {
            InventoryRepository repository = new InventoryRepository();
            GridViewProducts.DataSource = repository.GetAllProducts(); GridViewProducts.DataBind();
        }
        protected void btnAddProduct_Click(object sender, EventArgs e)
        {
            Product product = new Product
            {
                Productame = txtProductame.Text,
                Category = txtCategory.Text,
                Price = Convert.ToDecimal(txtPrice.Text),
                Quantity = Convert.ToInt32(txtQuantity.Text)
            };
            InventoryRepository repository = new InventoryRepository(); if (string.IsullOrEmpty(hfProductId.Value))
            {
                repository.AddProduct(product);
            }
            else
            {
                product.ProductId = Convert.ToInt32(hfProductId.Value); repository.UpdateProduct(product);
            }
            ĮoadProducts(); ClearForm();
        }
        FACULTY OF ENGINEERING AND TECHNOLOGY
        Department of Computer Science and Engineering
01CE1523 - .NET Technologies
Praveen(92400120314) BATCH: A |48
private void ClearForm()
        {
            hfProductId.Value = ""; txtProductame.Text = ""; txtCategory.Text = ""; txtPrice.Text = ""; txtQuantity.Text = ""; btnAddProduct.Text = "Add Product";
        }
        protected void GridViewProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            int productId = Convert.ToInt32(GridViewProducts.SelectedDataKey.Value
            );
            InventoryRepository repository = new InventoryRepository(); Product product = repository.GetAllProducts()
            .Find(p => p.ProductId == productId); hfProductId.Value = product.ProductId.ToString();
            txtProductame.Text = product.Productame; txtCategory.Text = product.Category; txtPrice.Text = product.Price.ToString(); txtQuantity.Text = product.Quantity.ToString();
            btnAddProduct.Text = "Update Product";
        }
        protected void GridViewProducts_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int productId = Convert.ToInt32(GridViewProducts.DataKeys[e.RowIndex].Value
            );
            InventoryRepository repository = new InventoryRepository(); repository.DeleteProduct(productId);
            ĮoadProducts();
        }
    }
}
FACULTY OF ENGINEERING AND TECHNOLOGY
Department of Computer Science and Engineering
01CE1523 - .NET Technologies
 | 