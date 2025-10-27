using Learning;
using System;
using System.Text.Json;

namespace Learning {
    internal class Back {
        public string EnviarDados() {
            //Criando um objeto 
            Pessoa pessoa = new Pessoa { Nome = "Vitor", idade = 18, hasDriverLicense = true };    
            //Converter para JSON
            string json = JsonSerializer.Serialize(pessoa);
            Console.WriteLine("JSON enviado pelo back-end: " + json);
            return json;

        }
    }

}
