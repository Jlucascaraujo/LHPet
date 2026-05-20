using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LHPet.Models;
using System.Runtime.InteropServices;

namespace LHPet.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        Cliente cliente1 = new Cliente(01, "Arthur A. Ferreira", "857.032.950-41", "arthur.antunes@sp.senai.br", "(11) 99999-9999", "Madruga");
        Cliente cliente2 = new Cliente(02, "General Kenobi", "123.456.789-00", "kenobi@general.com", "(21) 88888-8888", "Lil Anakin");
        Cliente cliente3 = new Cliente(03, "Soldier of God", "987.654.321-00", "soldier@godrick.com", "(31) 77777-7777", "Godrick");
        Cliente cliente4 = new Cliente(04, "Princesa Peaches", "111.222.333-44", "peaches@princess.com", "(41) 66666-6666", "Princesinha");
        Cliente cliente5 = new Cliente(05, "Linus Fuck Nvidia Torvalds", "555.666.777-88", "linus@nvidia.com", "(51) 55555-5555", "Penguinzinho");

        List<Cliente> listaClientes = new List<Cliente>();
        listaClientes.Add(cliente1);
        listaClientes.Add(cliente2);
        listaClientes.Add(cliente3);
        listaClientes.Add(cliente4);
        listaClientes.Add(cliente5);

        ViewBag.listaClientes = listaClientes;

        Fornecedor fornecedor1 = new Fornecedor(01, "Cruela de Vil", "12.345.678/0001-00", "cruela@vil.com", "(11) 99999-9999", "Rua dos Dalmatas, 123");
        Fornecedor fornecedor2 = new Fornecedor(02, "Hans Gruber", "987.654.321/0001-00", "hans@gruber.com", "(21) 88888-8888", "Nakatomi Plaza");
        Fornecedor fornecedor3 = new Fornecedor(03, "Paw Patrol", "321.654.987/0001-00", "paw@patrol.com", "(31) 77777-7777", "State Sanction Violence Street");
        Fornecedor fornecedor4 = new Fornecedor(04, "Bluey", "456.789.123/0001-00", "bluey@bluey.com", "(41) 66666-6666", "Bluey's House");
        Fornecedor fornecedor5 = new Fornecedor(05, "Dora the Explorer", "789.123.456/0001-00", "dora@explorer.com", "(51) 55555-5555", "Dora's House");

        List<Fornecedor> listaFornecedores = new List<Fornecedor>();
        listaFornecedores.Add(fornecedor1);
        listaFornecedores.Add(fornecedor2);
        listaFornecedores.Add(fornecedor3);
        listaFornecedores.Add(fornecedor4);
        listaFornecedores.Add(fornecedor5);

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
