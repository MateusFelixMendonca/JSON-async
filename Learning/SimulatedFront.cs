using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Learning {
    internal class SimulatedFront {
        public void ReceberDados(String json) {
            //converter o json para obj
            Pessoa pessoa = JsonSerializer.Deserialize<Pessoa>(json);
            Console.WriteLine($"Os dados recebidos são, nome = {pessoa.Nome}, Idade = {pessoa.idade}, possui carteira: {pessoa.hasDriverLicense}");
        }
    }
}
