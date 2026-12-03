using System.Runtime.InteropServices;

namespace Todo.Infrastructure.Persistance.Entities
{
    public class TodoItemTag
    {
        public Guid Id { get; set; }
        public Guid TodoItemId { get; set; }
        public TodoItem TodoItem { get; set; }

        public Guid TagId { get; set; }
        public Tag Tag { get; set; }
    }
}
