using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Todo.Test
{
    [TestFixture]
    internal class TododItemTest
    {
        [TestCase(-1, true, true)]
        [TestCase(-1, false, false)]
        [TestCase(1, false, false)]
        [TestCase(1, true, true)]
        [TestCase(0, false, false)]
        [TestCase(0, true, true)]
        public void Desarilize_WithDifferentDueDates_PreservesCompletionStatus(int dayFromToday, bool savedStatus, bool expectedStatus)
        {
            DateTime dueDate = DateTime.Today.AddDays(dayFromToday);

            string json = JsonSerializer.Serialize(new
            {
                Id = 1,
                Tittle = "Учебна задача",
                Description = "Подготовка за контролно",
                DueDate = dueDate,
                IsCompleted = savedStatus
            });

            TodoItem todo = JsonSerializer.Deserialize<TodoItem>(json);

            Assert.That(todo, Is.Not.Null);
            Assert.That(todo!.IsCompleted, Is.EqualTo(expectedStatus));
            Assert.That(todo.DueDate, Is.EqualTo(dueDate));
        }

    }

    
}
