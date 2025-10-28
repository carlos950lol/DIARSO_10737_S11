using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace buildercasa {
    internal class HouseBuilder {
        private bool garage = false;
        private bool estatuas = false;
        private bool jardin=false;
        private int piscinaAncho=0;
        private int piscinaLargo=0;
        private int canBanos = 0;
        private int canPuertas = 0;
        public HouseBuilder() {
        }
        public House Build() {
            return new House(garage,estatuas,jardin,piscinaAncho,piscinaLargo,canBanos,canPuertas);
        }
        public HouseBuilder ConGarage() {
            this.garage = true;
            return this;
        }
        public HouseBuilder ConEstatuas() {
            this.estatuas = true;
            return this;
        }
        public HouseBuilder ConJardin() {
            this.jardin = true;
            return this;
        }

        public HouseBuilder ConPiscina(int ancho, int largo) {
            this.piscinaAncho = ancho;
            this.piscinaLargo = largo;
            return this;
        }
        public HouseBuilder ConBanos(int nBanos)
        {
            this.canBanos= nBanos;
            return this;
        }
        public HouseBuilder ConPuertas(int nPuertas)
        {
            this.canPuertas = nPuertas;
            return this;
        }
    }
}
