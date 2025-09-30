using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4JLSC_LuceroLopez_06
{
    internal abstract class Vehiculos
    {
        public string marca;
        public string modelo;
        public int capacidad;
        public Vehiculos(string marca, string modelo, int capacidad)
        {
            this.marca = marca;
            this.modelo = modelo;
            this.capacidad = capacidad;
        }

        abstract public string Descripcion();
        abstract public string MedioTransporte();
    }
    class Terrestre : Vehiculos
    {
        private int ruedas;
        private string tipo_combustible;
       
        public Terrestre(int ruedas, string tipo_combustible, string marca, string modelo, int capacidad) : base(marca, modelo, capacidad)
        {
            this.ruedas = ruedas;
            this.tipo_combustible = tipo_combustible;
            this.marca = marca;
            this.modelo = modelo;
            this.capacidad = capacidad;

        }
        public override string Descripcion()
        {
            return $"Numero de ruedas: {ruedas}, Tipo de combustible: {tipo_combustible}, Marca: {marca}, Modelo: {modelo}, Capacidad Maxima: {capacidad}";
        }
        public override string MedioTransporte()
        {
            return "Transporte Terrestre";
        }
    }
    class Acuatico : Vehiculos
    {
        private string Tipo_propulsion;
        private string Material_casco;
        private string Marca;
        private string Modelo;
        private int Capacidad;
        public Acuatico(string tipo_propulsion, string material_casco, string marca, string modelo, int capacidad) : base(marca, modelo, capacidad)
        {
            this.Tipo_propulsion = tipo_propulsion;
            this.Material_casco = material_casco;
            this.Marca = marca;
            this.Modelo = modelo;
            this.Capacidad = capacidad;
        }
        public override string Descripcion()
        {
            return $"Tipo de propulsion: {Tipo_propulsion}, Material del casco: {Material_casco}, Marca: {marca}, Modelo: {modelo}, Capacidad Maxima: {capacidad}";
        }
        public override string MedioTransporte()
        {
            return "Transporte Acuatico";
        }
    }
    class Areo : Vehiculos
    {
        private double Envergadura_alas;
        private double Altitud_maxima;
        private new string marca;
        private string Modelo;
        private int Capacidad;
        public Areo(double alas, double altitud, string marca, string modelo, int capacidad) : base(marca, modelo, capacidad)
        {
            this.Envergadura_alas = alas;
            this.Altitud_maxima = altitud;
            this.marca = marca;
            this.Modelo = modelo;
            this.Capacidad = capacidad;

        }
        public override string Descripcion()
        {
            return $"Envergadura Alas: {Envergadura_alas}M, Altitud Maxima: {Altitud_maxima}M, Marca: {marca}, Modelo: {modelo}, Capacidad Maxima: {capacidad}";
        }
        public override string MedioTransporte()
        {
            return "Transporte Areo";
        }
    }
}


