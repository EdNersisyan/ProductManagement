using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Backend_AdoNet.Controllers
{
    [Route("api/")]
    [ApiController]
    public class PrController : Controller
    {
        [HttpGet]
        public IActionResult ListAll()
        {
            const string connectionString =
                "Server=DESKTOP-R6BSAS4; Database=ProductManagement; Integrated Security=True; TrustServerCertificate=True;";

            const string queryString =
                "SELECT [ProductId], " +
                "[Name], " +
                "[Description], " +
                "[Price], " +
                "[Category], " +
                "[StockQuantity] " +
                "FROM [ProductManagement].[dbo].[Products]";

            var products = new List<ClProduct>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(queryString, connection);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var product = new ClProduct
                            {
                                ProductId = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Description = reader.GetString(2),
                                Price = reader.GetDecimal(3),
                                Category = reader.GetString(4),
                                StockQuantity = reader.GetInt32(5)
                            };
                            products.Add(product);
                        }
                    }
                }
                catch (Exception ex)
                {
                    return Ok("Error");
                }
            }

            return Ok(products);
        }

        [HttpGet("/find/{id}")]
        public async Task<ActionResult<ClProduct>> FindProduct(int id)
        {
            string connectionString = 
                "Server=DESKTOP-R6BSAS4; Database=ProductManagement; Integrated Security=True; TrustServerCertificate=True;";

            string query = "SELECT [ProductId], " +
                "[Name], " +
                "[Description], " +
                "[Price], " +
                "[Category], " +
                "[StockQuantity] " +
                "FROM ProductManagement.dbo.Products " +
                $"WHERE ProductId = {id}";

            ClProduct product = null;

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                await connection.OpenAsync();
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        product = new ClProduct
                        {
                            ProductId = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Description = reader.GetString(2),
                            Price = reader.GetDecimal(3),
                            Category = reader.GetString(4),
                            StockQuantity = reader.GetInt32(5)
                        };
                    }
                }
            }

            if (product == null)
            {
                return Ok(new { status = "no" });
            }

            return Ok(product);
        }

        [HttpPost("/add")]
        public async Task<ActionResult<ClProduct>> AddProduct([FromBody] ClProduct product)
        {
            const string connectionString =
                "Server=DESKTOP-R6BSAS4; Database=ProductManagement; Integrated Security=True; TrustServerCertificate=True;";

            const string selectQuery =
                "SELECT [ProductId], [Name], [Description], [Price], [Category], [StockQuantity] " +
                "FROM [ProductManagement].[dbo].[Products]";

            const string insertQuery =
                "INSERT INTO [ProductManagement].[dbo].[Products] " +
                "(Name, Description, Price, Category, StockQuantity) " +
                "VALUES (@Name, @Description, @Price, @Category, @StockQuantity)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    await connection.OpenAsync();

                    using (SqlCommand selectCommand = new SqlCommand(selectQuery, connection))
                    using (SqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            if (
                                reader.GetString(1) == product.Name &&
                                reader.GetString(2) == product.Description &&
                                reader.GetString(4) == product.Category)
                            {
                                return Ok(new { status = "no" });
                            }
                        }
                    }

                    using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@Name", product.Name);
                        insertCommand.Parameters.AddWithValue("@Description", product.Description);
                        insertCommand.Parameters.AddWithValue("@Price", product.Price);
                        insertCommand.Parameters.AddWithValue("@Category", product.Category);
                        insertCommand.Parameters.AddWithValue("@StockQuantity", product.StockQuantity);

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
                catch (Exception ex)
                {
                    return Ok(new { status = "error", message = ex.Message });
                }
            }

            return Ok(new { status = "ok" });
        }

        [HttpPut("/edit/{id}")]
        public async Task<ActionResult> EditProduct(int id, [FromBody] ClProduct product)
        {
            const string connectionString =
                "Server=DESKTOP-R6BSAS4; Database=ProductManagement; Integrated Security=True; TrustServerCertificate=True;";

            const string command =
                "SELECT COUNT(*) FROM ProductManagement.dbo.Products WHERE ProductId = @ProductId";

            const string command2 =
                "UPDATE ProductManagement.dbo.Products " +
                "SET Name = @Name, Description = @Description, Price = @Price, " +
                "Category = @Category, StockQuantity = @StockQuantity " +
                "WHERE ProductId = @ProductId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    await connection.OpenAsync();

                    using (SqlCommand checkCommand = new SqlCommand(command, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@ProductId", id);

                        int count = (int)await checkCommand.ExecuteScalarAsync();

                        if (count == 0)
                        {
                            return Ok(new { status = "no" });
                        }
                    }

                    using (SqlCommand updateCommand = new SqlCommand(command2, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@ProductId", id);
                        updateCommand.Parameters.AddWithValue("@Name", product.Name);
                        updateCommand.Parameters.AddWithValue("@Description", product.Description);
                        updateCommand.Parameters.AddWithValue("@Price", product.Price);
                        updateCommand.Parameters.AddWithValue("@Category", product.Category);
                        updateCommand.Parameters.AddWithValue("@StockQuantity", product.StockQuantity);

                        await updateCommand.ExecuteNonQueryAsync();
                    }

                    return Ok(new { status = "ok" });
                }
                catch (Exception ex)
                {
                    return Ok(new { status = "error", message = ex.Message });
                }
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            const string connectionString =
                "Server=DESKTOP-R6BSAS4; Database=ProductManagement; Integrated Security=True; TrustServerCertificate=True;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    await connection.OpenAsync();

                    const string command = "SELECT COUNT(*) FROM ProductManagement.dbo.Products WHERE ProductId = @ProductId";
                    using (SqlCommand checkCommand = new SqlCommand(command, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@ProductId", id);
                        int count = (int)await checkCommand.ExecuteScalarAsync();
                        if (count == 0)
                        {
                            return Ok(new { status = "no" });
                        }
                    }

                    const string command1 = "DELETE FROM ProductManagement.dbo.Products WHERE ProductId = @ProductId";
                    using (SqlCommand deleteCommand = new SqlCommand(command1, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@ProductId", id);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }

                    const string command2 = "SELECT COUNT(*) FROM ProductManagement.dbo.Products";
                    int remainingCount;
                    using (SqlCommand countCommand = new SqlCommand(command2, connection))
                    {
                        remainingCount = (int)await countCommand.ExecuteScalarAsync();
                    }

                    const string command3 = "DBCC CHECKIDENT ('Products', RESEED, @NewSeed)";
                    using (SqlCommand reseedCommand = new SqlCommand(command3, connection))
                    {
                        reseedCommand.Parameters.AddWithValue("@NewSeed", remainingCount);
                        await reseedCommand.ExecuteNonQueryAsync();
                    }

                    return Ok(new { status = "ok" });
                }
                catch (Exception ex)
                {
                    return Ok(new { status = "error", message = ex.Message });
                }
            }
        }

    }
}
