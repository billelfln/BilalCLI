using System;
using System.IO;
using System.Data;
using System.Text;
using MySql.Data.MySqlClient;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("No command provided.");
            return;
        }

        string command = args[0];

        switch (command)
        {
            case "make:model":
                MakeModel(args);
                break;

            case "new":
                CreateProject(args);
                break;

            case "make:controller":
                MakeController(args);
                break;

            case "make:crud":
                if (args.Length < 2)
                {
                    Console.WriteLine("Model name is required.");
                }
                else
                {
                    MakeCrud(args[1]);
                }
                break;

            default:
                Console.WriteLine("Command not found.");
                break;
        }
    }

    static void MakeModel(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("Model name is required.");
            return;
        }

        string modelName = args[1];

        // تحقق من وجود الخيار --table
        int tableIndex = Array.FindIndex(args, a => a.Equals("--table", StringComparison.OrdinalIgnoreCase));
        string tableName;

        if (tableIndex != -1 && args.Length > tableIndex + 1)
        {
            tableName = args[tableIndex + 1];
        }
        else
        {
            // إذا لم يتم تمرير الجدول، اسأل المستخدم أو افترض اسم الجدول نفسه
            Console.Write($"Enter table name for model '{modelName}' (or press Enter to use '{modelName}'): ");
            string input = Console.ReadLine();
            tableName = string.IsNullOrWhiteSpace(input) ? modelName : input;
        }

        MakeModelFromTable(modelName, tableName);
    }

    static void MakeController(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("Controller name is required.");
            return;
        }

        string controllerName = args[1];

        string template = File.ReadAllText("Templates/controller.tpl");
        string code = template.Replace("{{ControllerName}}", controllerName);

        Directory.CreateDirectory("Controllers");
        File.WriteAllText($"Controllers/{controllerName}.cs", code);

        Console.WriteLine($"Controller {controllerName} created.");
    }

    static void CreateProject(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("Project name is required.");
            return;
        }

        string projectName = args[1];

        Directory.CreateDirectory(projectName);
        Directory.CreateDirectory($"{projectName}/Models");
        Directory.CreateDirectory($"{projectName}/Controllers");
        Directory.CreateDirectory($"{projectName}/Views");
        Directory.CreateDirectory($"{projectName}/Services");

        Console.WriteLine($"Project {projectName} created successfully.");
    }

    static void MakeCrud(string name)
    {
        // 1️⃣ توليد Model
        string modelTemplate = File.ReadAllText("Templates/model.tpl");
        string modelCode = modelTemplate.Replace("{{ModelName}}", name);

        Directory.CreateDirectory("Models");
        File.WriteAllText($"Models/{name}.cs", modelCode);
        Console.WriteLine($"Model {name} created.");

        // 2️⃣ توليد Controller
        string controllerName = $"{name}Controller";
        string controllerTemplate = File.ReadAllText("Templates/controller.tpl");
        string controllerCode = controllerTemplate.Replace("{{ControllerName}}", controllerName);

        Directory.CreateDirectory("Controllers");
        File.WriteAllText($"Controllers/{controllerName}.cs", controllerCode);
        Console.WriteLine($"Controller {controllerName} created.");
    }

    static void MakeModelFromTable(string modelName, string tableName)
    {
        try
        {
            string connectionString = "Server=127.0.0.1;Database=mydatabase;Uid=root;Pwd=;";

            using var connection = new MySqlConnection(connectionString);
            connection.Open();

            var cmd = new MySqlCommand($"SHOW COLUMNS FROM {tableName}", connection);
            using var reader = cmd.ExecuteReader();

            StringBuilder code = new StringBuilder();

            code.AppendLine("namespace Models");
            code.AppendLine("{");
            code.AppendLine($"    public class {modelName}");
            code.AppendLine("    {");

            while (reader.Read())
            {
                string columnName = reader["Field"].ToString();
                string dataType = reader["Type"].ToString().ToLower();
                string isNullable = reader["Null"].ToString();

                string csharpType = MapMySqlTypeToCSharp(dataType);

                if (isNullable == "YES" && csharpType != "string" && csharpType != "byte[]")
                {
                    csharpType += "?";
                }

                code.AppendLine($"        public {csharpType} {columnName} {{ get; set; }}");
            }

            code.AppendLine("    }");
            code.AppendLine("}");

            Directory.CreateDirectory("Models");

            string filePath = Path.Combine("Models", $"{modelName}.cs");
            File.WriteAllText(filePath, code.ToString());

            Console.WriteLine($"✅ Model '{modelName}' successfully created from table '{tableName}'.");
        }
        catch (MySqlException ex)
        {
            Console.WriteLine($"❌ MySQL Error: {ex.Message}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"❌ File Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Unexpected Error: {ex.Message}");
        }
    }

    static string MapMySqlTypeToCSharp(string mysqlType)
    {
        if (mysqlType.StartsWith("int"))
            return "int";

        if (mysqlType.StartsWith("bigint"))
            return "long";

        if (mysqlType.StartsWith("smallint"))
            return "short";

        if (mysqlType.StartsWith("tinyint(1)"))
            return "bool";

        if (mysqlType.StartsWith("tinyint"))
            return "byte";

        if (mysqlType.StartsWith("decimal") || mysqlType.StartsWith("numeric"))
            return "decimal";

        if (mysqlType.StartsWith("float"))
            return "float";

        if (mysqlType.StartsWith("double"))
            return "double";

        if (mysqlType.StartsWith("datetime") || mysqlType.StartsWith("timestamp"))
            return "DateTime";

        if (mysqlType.StartsWith("date"))
            return "DateTime";

        if (mysqlType.StartsWith("time"))
            return "TimeSpan";

        if (mysqlType.Contains("char") || mysqlType.Contains("text"))
            return "string";

        if (mysqlType.StartsWith("blob") || mysqlType.StartsWith("binary"))
            return "byte[]";

        return "string";
    }
}