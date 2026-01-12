using System;
using GestorDeAtivos.Services;

class Program
{
    static void Main(string[] args)
    {
        AssetManager manager = new AssetManager();
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("=== SISTEMA DE GESTÃO DE ATIVOS ===");
            Console.WriteLine("1 - Cadastrar ativo");
            Console.WriteLine("2 - Listar ativos");
            Console.WriteLine("3 - Remover ativo");
            Console.WriteLine("0 - Sair");
            Console.Write("\nEscolha uma opção: ");

            string option = Console.ReadLine()!;

            Console.Clear();

            switch (option)
            {
                case "1":
                    Console.Write("Nome do ativo: ");
                    string name = Console.ReadLine()!;

                    Console.Write("Tipo do ativo: ");
                    string type = Console.ReadLine()!;

                    Console.Write("Status (Ativo / Manutenção / Baixado): ");
                    string status = Console.ReadLine()!;

                    Console.Write("Responsável: ");
                    string responsible = Console.ReadLine()!;

                    manager.AddAsset(name, type, status, responsible);
                    Console.WriteLine("\nAtivo cadastrado com sucesso!");
                    Pause();
                    break;

                case "2":
                    manager.ListAssets();
                    Pause();
                    break;

                case "3":
                    Console.Write("Digite o ID do ativo para remover: ");
                    int id = int.Parse(Console.ReadLine()!);

                    manager.RemoveAsset(id);
                    Pause();
                    break;

                case "0":
                    running = false;
                    Console.WriteLine("Encerrando o sistema...");
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    Pause();
                    break;
            }
        }
    }

    static void Pause()
    {
        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }
}
