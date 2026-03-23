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
                model.Operand1 = 0;
                model.Operand2 = 0;
                model.Operation = null;
                model.Result = 0;
                ModelState.Clear();

                return View(model);
            }

            if (ModelState.IsValid)
            {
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
                        else
                            ModelState.AddModelError("", "Деление на ноль невозможно");
                        break;
                    default:
                        ModelState.AddModelError("Operation", "Выберите операцию");
                        break;
                }

                if (ModelState.IsValid && model.Result != 0)
                {
                    string expression = $"{model.Operand1} {model.Operation} {model.Operand2} = {model.Result}";
                    HttpCookie cookie = new HttpCookie("CalculatorExpression");
                    cookie.Value = expression;
                    cookie.Expires = DateTime.Now.AddDays(7);
                    Response.Cookies.Add(cookie);
                }
            }


            return View(model);
        }
        public ActionResult ResultDetails()
        {
            return View();
        }
    }
}