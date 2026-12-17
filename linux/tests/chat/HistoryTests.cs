using System;
using System.Linq;
using TwitchChatWindow;

internal static class HistoryTests
{
    private static void Check(bool condition, string description)
    {
        if (!condition)
            throw new Exception(description);
    }

    public static void Run()
    {
        var chat = new ChatHistory();
        var idle = Array.Empty<IrcLine>();
        IrcLine Message(int id) => IrcLine.Parse($"@id={id} :guest!a@b PRIVMSG #test :Message {id}");

        chat.Update(idle, true, 0);
        chat.Update(idle, false, 50);
        chat.Update(idle, false, 500);
        Check(chat.Visibility == 0, "Empty background chat should disappear.");
        Check(chat.Update([Message(1)], false, 1000) == 0 && chat.Visibility == 1, "First message should wake chat.");
        Check(chat.Update([Message(2)], false, 26000) == 1, "A new message should append.");
        chat.Update(idle, false, 55999);
        Check(chat.Visibility == 1 && !chat.Fading, "Each message should give another 30 seconds.");
        chat.Update(idle, false, 56200);
        Check(chat.Fading && chat.Visibility > 0 && chat.Visibility < 1, "Chat should fade gradually.");
        chat.Update([Message(3)], false, 56300);
        Check(chat.Visibility == 1 && chat.Count == 1, "A new message should cancel the fade and start a fresh view.");
        chat.Update(idle, false, 87000);
        Check(chat.Visibility == 0, "Quiet chat should become fully transparent.");
        chat.Update([IrcLine.Parse("@target-msg-id=2 CLEARMSG #test :Message 2")], false, 88000);
        Check(chat.Visibility == 0, "Moderation should not wake the overlay.");
        chat.Update(idle, true, 89000);
        chat.Update(idle, true, 159000);
        Check(chat.Visibility == 1 && chat.Count == 2 && chat[0].Id == "1" && chat[1].Id == "3",
            "Focus should keep all remaining messages visible.");
        chat.Update(idle, false, 160000);
        chat.Update(idle, false, 160500);
        Check(chat.Visibility == 0, "Leaving history should not renew an expired timer.");

        chat.Update(Enumerable.Range(4, 600).Select(Message).ToArray(), false, 161000);
        Check(chat.Count <= 240 && chat[chat.Count - 1].Id == "603", "The live view should follow a large burst.");
        chat.Update(idle, true, 170000);
        Check(chat.Count == 602 && chat[0].Id == "1", "History should outlive the live view limit.");
        chat.Update(idle, false, 190000);
        Check(chat.Visibility == 1, "Leaving history early should keep a recent chat visible.");
        chat.Update(idle, false, 191500);
        Check(chat.Visibility == 0, "Focus should not extend the original deadline.");
        chat.Clear();
        chat.Update(idle, true, 192000);
        Check(chat.Count == 0, "Switching channels should reset history.");
        Console.WriteLine("Chat visibility, moderation and session history passed.");
    }
}
