using System.Diagnostics.Contracts;

namespace EspacioCalculadora{
    public class Calculadora{
        double dato;
        public double GetDato(){
            return dato;
        }
        public void SetDato(double valor){
            dato = valor;
        }
        public double Resultado(){
            return dato;
        }

        // metodos
        public void Sumar(double termino){
            dato += termino;
        }
        public void Restar(double termino){
            dato -= termino;
        }
        public void Multiplicar(double termino){
            dato *= termino;
        }
        public void Dividir(double termino){
            dato /= termino;
        }
        public void Limpiar(){
            dato = 0;
        }
        
    }

}