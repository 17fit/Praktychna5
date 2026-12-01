using System;
using System.Collections.Generic;

interface ICommand
{
    void Execute();
    void Undo();
}

class TextEditor
{
    public string Text = "";
}

class WriteCommand : ICommand
{
    private TextEditor editor;
    private string addedText;

    public WriteCommand(TextEditor editor, string addedText)
    {
        this.editor = editor;
        this.addedText = addedText;
    }

    public void Execute()
    {
        editor.Text += addedText;
    }

    public void Undo()
    {
        editor.Text = editor.Text.Substring(0, editor.Text.Length - addedText.Length);
    }
}

class ClearCommand : ICommand
{
    private TextEditor editor;
    private string backup = "";

    public ClearCommand(TextEditor editor)
    {
        this.editor = editor;
    }

    public void Execute()
    {
        backup = editor.Text;
        editor.Text = "";
    }

    public void Undo()
    {
        editor.Text = backup;
    }
}

class EditorInvoker
{
    private Stack<ICommand> history = new Stack<ICommand>();

    public void Run(ICommand command)
    {
        command.Execute();
        history.Push(command);
    }

    public bool UndoLast()
    {
        if (history.Count == 0)
        {
            return false;
        }

        ICommand command = history.Pop();
        command.Undo();
        return true;
    }
}

static class CommandDemo
{
    public static void Run()
    {
        TextEditor editor = new TextEditor();
        EditorInvoker invoker = new EditorInvoker();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Поточний текст: \"" + editor.Text + "\"");
            Console.WriteLine("1. Дописати текст");
            Console.WriteLine("2. Очистити текст");
            Console.WriteLine("3. Скасувати останню дію");
            Console.WriteLine("0. Назад");

            int choice = Input.ReadInt("Оберіть дію: ", 0, 3);

            if (choice == 1)
            {
                string text = Input.ReadText("Введіть текст: ");
                invoker.Run(new WriteCommand(editor, text + " "));
            }
            else if (choice == 2)
            {
                invoker.Run(new ClearCommand(editor));
            }
            else if (choice == 3)
            {
                if (!invoker.UndoLast())
                {
                    Console.WriteLine("Немає дій для скасування");
                }
            }
            else
            {
                return;
            }
        }
    }
}