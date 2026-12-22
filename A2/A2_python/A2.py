class Message:
    def __init__(self, source, destination, context):
        self.Source = source
        self.Destination = destination
        self.Context = context


class Person:
    def __init__(self, person_id, name, contacts, chats):
        self.ID = person_id
        self.Name = name
        self.Contacts = contacts
        self.Chats = chats

    def AddContact(self, person):
        self.Contacts.append(person)

    def SendMessage(self, message):
        target = message.Destination
        self.Chats.setdefault(target.ID, []).append(message)
        target.Chats.setdefault(self.ID, []).append(message)
