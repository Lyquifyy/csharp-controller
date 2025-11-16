using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private static List<string> tasks = new();

    [HttpGet]
    public IActionResult GetTasks() => Ok(tasks);

    [HttpPost]
    public IActionResult AddTask([FromBody] string task)
    {
        tasks.Add(task);
        return Ok(tasks);
    }

    [HttpPut("{index}")]
    public IActionResult EditTask(int index, [FromBody] string updatedTask)
    {
        if (index < 0 || index >= tasks.Count)
            return NotFound("Task not found");

        tasks[index] = updatedTask;
        return Ok(tasks);
    }

    [HttpDelete("{index}")]
    public IActionResult DeleteTask(int index)
    {
        if (index < 0 || index >= tasks.Count) return NotFound();
        tasks.RemoveAt(index);
        return Ok(tasks); 
    }
}