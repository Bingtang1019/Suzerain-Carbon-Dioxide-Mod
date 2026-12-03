



















using System.Collections.Generic;

namespace FakeDialogueSystem
{
    
    public sealed class Field
    {
        public string title;
        public string value;
        public int type;
        public string typeString;

        public Field() { }

        public Field(string t, string v, int ty, string ts)
        {
            title = t; value = v; type = ty; typeString = ts;
        }

        public Field(Field src)
        {
            title = src.title; value = src.value; type = src.type; typeString = src.typeString;
        }
    }

    
    public sealed class Link
    {
        public int originConversationID;
        public int originDialogueID;
        public int destinationConversationID;
        public int destinationDialogueID;
        public int isConnector;
        public int priority;

        public Link() { }

        public Link(Link src)
        {
            originConversationID = src.originConversationID;
            originDialogueID = src.originDialogueID;
            destinationConversationID = src.destinationConversationID;
            destinationDialogueID = src.destinationDialogueID;
            isConnector = src.isConnector;
            priority = src.priority;
        }
    }

    
    public class DialogueEntry
    {
        public int id;
        public int conversationID;
        public bool isRoot;
        public bool isGroup;
        public int ActorID;
        public int ConversantID;
        public List<Field> fields = new List<Field>();
        public List<Link> outgoingLinks = new List<Link>();
        public string conditionsString = "";
        public string userScript = "";
        public string Sequence = "";

        
        
        
        public string currentDialogueText = "";
        public string currentLocalizedDialogueText = "";
        public string currentMenuText = "";
        public string currentLocalizedMenuText = "";
        public string currentSequence = "";

        public DialogueEntry() { }

        
        public DialogueEntry(DialogueEntry src)
        {
            id = src.id;
            conversationID = src.conversationID;
            isRoot = src.isRoot;
            isGroup = src.isGroup;
            ActorID = src.ActorID;
            ConversantID = src.ConversantID;
            conditionsString = src.conditionsString;
            userScript = src.userScript;
            Sequence = src.Sequence;
            currentSequence = src.currentSequence;
            fields = new List<Field>();
            for (int i = 0; i < src.fields.Count; i++) fields.Add(new Field(src.fields[i]));
            outgoingLinks = new List<Link>();
            for (int i = 0; i < src.outgoingLinks.Count; i++) outgoingLinks.Add(new Link(src.outgoingLinks[i]));
        }

        



        public List<Link> CopyLinks(List<Link> srcLinks)
        {
            var r = new List<Link>();
            if (srcLinks == null) return r;
            for (int i = 0; i < srcLinks.Count; i++)
            {
                var l = new Link(srcLinks[i]);
                l.originConversationID = conversationID;
                l.originDialogueID = id;
                r.Add(l);
            }
            return r;
        }
    }

    
    public class Conversation
    {
        public int id;
        public List<DialogueEntry> dialogueEntries = new List<DialogueEntry>();

        private readonly Dictionary<int, DialogueEntry> _lookup = new Dictionary<int, DialogueEntry>();

        
        public int nextId = 1;

        
        public bool stripFields;

        public DialogueEntry GetDialogueEntry(int entryId)
        {
            DialogueEntry e;
            return _lookup.TryGetValue(entryId, out e) ? e : null;
        }

        public void AddDialogueEntry(DialogueEntry e)
        {
            if (e == null) return;
            dialogueEntries.Add(e);
            _lookup[e.id] = e;
        }

        



        public DialogueEntry AddNewDialogueEntry(DialogueEntry source, string text, int actorID, bool isPlayer)
        {
            var e = new DialogueEntry();
            e.id = nextId++;
            e.conversationID = id;
            e.ActorID = actorID;
            e.ConversantID = 0;
            if (source != null)
            {
                
                
                
                e.conditionsString = source.conditionsString;
                e.Sequence = source.Sequence;
            }
            e.fields.Add(new Field("Dialogue Text", text, 0, ""));
            if (stripFields) e.fields = null;      
            AddDialogueEntry(e);
            return e;
        }
    }

    
    public sealed class DialogueDatabase
    {
        public List<Conversation> conversations = new List<Conversation>();

        public Conversation GetConversation(int convId)
        {
            for (int i = 0; i < conversations.Count; i++)
                if (conversations[i].id == convId) return conversations[i];
            return null;
        }

        public DialogueEntry GetDialogueEntry(int convId, int entryId)
        {
            var c = GetConversation(convId);
            return c == null ? null : c.GetDialogueEntry(entryId);
        }
    }

    
    public sealed class DatabaseManager
    {
        public DialogueDatabase defaultDatabase;
        public DialogueDatabase masterDatabase;
        public List<DialogueDatabase> loadedDatabases = new List<DialogueDatabase>();
    }

    
    public sealed class ConversationModel
    {
        public DialogueDatabase m_database;
    }

    



    public static class DialogueManager
    {
        public static DialogueDatabase MasterDatabase;
        public static DatabaseManager DatabaseManager;
        public static ConversationModel conversationModel;
        public static DialogueDatabase Instance;
    }
}
