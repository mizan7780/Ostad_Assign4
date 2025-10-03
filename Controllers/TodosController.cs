using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ostad_Assign4.DTOs;
using Ostad_Assign4.Model;
using Ostad_Assign4.Services;

namespace Ostad_Assign4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController : ControllerBase
    {
        private readonly TodoItemService _todoService;

        public TodosController(TodoItemService todoService)
        {
            _todoService = todoService;
        }

        // GET: api/todos
        [HttpGet]
        public ActionResult<IEnumerable<TodoItem>> GetAll()
        {
            return Ok(_todoService.GetAll());
        }

        // GET: api/todos/{id}
        [HttpGet("{id}")]
        public ActionResult<TodoItem> GetById(int id)
        {
            var todo = _todoService.GetById(id);
            if (todo is null) return NotFound();
            return Ok(todo);
        }

        // POST: api/todos
        [HttpPost]
        public ActionResult<TodoItem> Create(CreateTodoItemDto dto)
        {
            var todo = _todoService.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
        }

        // PUT: api/todos/{id}
        [HttpPut("{id}")]
        public ActionResult<TodoItem> Update(int id, UpdateTodoItemDto dto)
        {
            var updatedTodo = _todoService.Update(id, dto);
            if (updatedTodo is null) return NotFound();
            return Ok(updatedTodo);
        }

        // DELETE: api/todos/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _todoService.Delete(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
