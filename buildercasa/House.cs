using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace buildercasa {
    internal class House {
        public bool Garage { get; set; }
        public bool Estatuas { get; set; }
        public bool Jardin { get; set; }
        public int PiscinaAncho { get; set; }
        public int PiscinaLargo { get; set; }
        public int Banos { get; set; }
        public int Puertas { get; set; }

        public House(bool garage, bool estatuas, bool jardin, int piscinaAncho, int piscinaLargo,int canBanos,int canPuertas) {
            Garage = garage;
            Estatuas = estatuas;
            Jardin = jardin;
            PiscinaAncho = piscinaAncho;
            PiscinaLargo = piscinaLargo;
            Banos = canBanos;
            Puertas = canPuertas;

        }

        public override string? ToString() {
            return $"Casa{(Garage ? " con Garage" : "")}{(Estatuas ? " con Estatuas" :  "")}{(Banos>0? $" con {Banos} Baños " : "")}{(Puertas > 0 ? $" con {Puertas} Puertas" : "")}" +
                $"{(Jardin ? " con Jardin" : "")}{(PiscinaAncho>0 ? $" con Piscina de {PiscinaAncho}x{PiscinaLargo}" : "")}";
        }
    }
}
