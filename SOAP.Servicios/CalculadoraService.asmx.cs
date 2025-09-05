using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace SOAP.Servicios
{
    /// <summary>
    /// Summary description for CalculadoraService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class CalculadoraService : System.Web.Services.WebService
    {

        [WebMethod]
        public string HelloWorld()
        {
            return "Hello World";
        }
        /// <summary>
        /// Metodo que suma dos enteros
        /// Creado por Reyli 02/09/2025
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        [WebMethod(Description ="Mi primer metodo SOAP")]
        public int Sumar(int a, int b)
        { 
            return a + b; 
        }
        [WebMethod(Description = "Resta dos enteros")]
        public int Restar(int a, int b)
        {
            return a - b;
        }
        [WebMethod(Description = "Multiplicacion")]
        public int Multiplicacion(int a, int b)
        {
            return a * b;
        }
        [WebMethod(Description = "Division")]
        public int Division(int a, int b)
        {
            return a / b;
        }
    }
}
