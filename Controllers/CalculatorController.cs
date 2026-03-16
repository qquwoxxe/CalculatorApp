using CalculatorApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CalculatorApp.Controllers
{
    public class CalculatorController : Controller
    {
        // GET: Calculator
        public ActionResult Index()
        {
            return View(new CalculatorModel());
        }

        [HttpPost]
        public ActionResult Index(CalculatorModel model, string submitButton)
        {
            ViewBag.ExpectedValue = 13;

            if (submitButton == "Очистить")
            {
                // Очищаем модель
                model.Operand1 = 0;
                model.Operand2 = 0;
                model.Operation = null;
                model.Result = 0;
                ModelState.Clear();

                return View(model);
            }

            switch (model.Operation)
            {
                case "+":
                    model.Result = model.Operand1 + model.Operand2;
                    break;
                case "-":
                    model.Result = model.Operand1 - model.Operand2;
                    break;
                case "*":
                    model.Result = model.Operand1 * model.Operand2;
                    break;
                case "/":
                    if (model.Operand2 != 0)
                        model.Result = model.Operand1 / model.Operand2;
                    break;
            }

            return View(model);
        }
    }
}