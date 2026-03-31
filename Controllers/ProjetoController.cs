using Microsoft.AspNetCore.Mvc;

public class ProjetoController : Controller
{
    private readonly IProjetoRepository _repository;

    public ProjetoController(IProjetoRepository repository)
    {
        _repository = repository;
    }

    public IActionResult Index()
    {
        return View(_repository.GetAll());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Projeto projeto)
    {
        if (projeto.Ano != DateTime.Now.Year)
        {
            ModelState.AddModelError("Ano", "Ano deve ser o atual");
        }

        if (ModelState.IsValid)
        {
            _repository.Add(projeto);
            _repository.Save();
            return RedirectToAction("Index");
        }

        return View(projeto);
    }

    public IActionResult Edit(int id)
    {
        var projeto = _repository.GetById(id);
        return View(projeto);
    }

    [HttpPost]
    public IActionResult Edit(Projeto projeto)
    {
        if (projeto.Ano != DateTime.Now.Year)
        {
            ModelState.AddModelError("Ano", "Ano deve ser o atual");
        }

        if (ModelState.IsValid)
        {
            _repository.Update(projeto);
            _repository.Save();
            return RedirectToAction("Index");
        }

        return View(projeto);
    }

    public IActionResult Delete(int id)
    {
        _repository.Delete(id);
        _repository.Save();
        return RedirectToAction("Index");
    }
}