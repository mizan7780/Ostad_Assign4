using Ostad_Assign4.DTOs;
using Ostad_Assign4.Model;

namespace Ostad_Assign4.Services
{
    public class TodoItemService
    {
        private readonly List<TodoItem> _todos = new()
        {
            new TodoItem { Id = 1, Title = "Learn .NET Web API From Ostad", IsCompleted = false },
            new TodoItem { Id = 2, Title = "Build To-Do app", IsCompleted = true }
        };

        public IEnumerable<TodoItem> GetAll() => _todos;

        public TodoItem? GetById(int id) => _todos.FirstOrDefault(t => t.Id == id);

        public TodoItem Create(CreateTodoItemDto dto)
        {
            var newTodo = new TodoItem
            {
                Id = _todos.Count > 0 ? _todos.Max(t => t.Id) + 1 : 1,
                Title = dto.Title,
                IsCompleted = dto.IsCompleted
            };
            _todos.Add(newTodo);
            return newTodo;
        }

        public TodoItem? Update(int id, UpdateTodoItemDto dto)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo is null) return null;

            todo.Title = dto.Title;
            todo.IsCompleted = dto.IsCompleted;
            return todo;
        }

        public bool Delete(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo is null) return false;

            _todos.Remove(todo);
            return true;
        }
    }
}
