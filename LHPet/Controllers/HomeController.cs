using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LHPet.Models;
using AspNetCoreGeneratedDocument;

namespace LHPet.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {

        Cliente cliente1 = new Cliente(01, "Arthur A. Ferreira", "123.456.789-00", "arthur@senai.br", "Madruga");
        Cliente cliente2 = new Cliente(2, "Ada Lovelace", "543.123.789-00", "ada@sesi.br", "Byron");

        List<Cliente> listaClientes = new List<Cliente>();
        listaClientes.Add(cliente1);
        listaClientes.Add(cliente2);


        Fornecedor fornecedor1 = new Fornecedor(01, "C# PET S/A", "14.182.102.0001-80", "c-sharp@pet.org");
        Fornecedor fornecedor2 = new Fornecedor(02, "Ctrl Alt Dog", "15.833.3308.0001-70", "ctrl@dog.com");


        List<Fornecedor> listaFornecedores = new List<Fornecedor>();
        listaFornecedores.Add(fornecedor1);
        listaFornecedores.Add(fornecedor2);


        ViewBag.listaClientes = listaClientes;
        ViewBag.listaFornecedores = listaFornecedores;
        
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
