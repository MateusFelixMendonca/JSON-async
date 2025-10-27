using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learning {
    internal class Principal {
        private static async Task Main(string[] args) {
            Back backend = new Back();
            SimulatedFront frontend = new SimulatedFront();
            Console.WriteLine("Iniciando..");
            // pega os dados do back e armazena em json
            string json = backend.EnviarDados();
            await StartAsync();
            // envia para o front que printa
            frontend.ReceberDados(json);
        }
        static async Task StartAsync() {
            Console.WriteLine("Esperando 2 segundos...");
            await Task.Delay(2000); // espera 2 segundos, evitando travar operações que estao ocorrendo.
            Console.WriteLine("Terminou!");
        }
    }
}
