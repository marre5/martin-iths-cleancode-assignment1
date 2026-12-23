namespace CrmApp;

public interface INoteService
{
    List<Note> GetNotes();
    void AddNote(Note n);
    void DeleteNote(int id);
}

public class NoteService : INoteService
{
    private readonly INoteRepository _notes;

    public NoteService(INoteRepository notes)
    {
        _notes = notes;
    }

    public List<Note> GetNotes() => _notes.GetAll();

    public void AddNote(Note n)
    {
        _notes.Add(n);
    }

    public void DeleteNote(int id)
    {
        _notes.Delete(id);
    }
}
