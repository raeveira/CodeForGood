(function () {
    const messageList = document.querySelector('.MessageList[data-requirement-id]');
    if (!messageList) return;

    const requirementId = messageList.dataset.requirementId;
    const dealId = messageList.dataset.dealId;
    const currentUser = (messageList.dataset.currentUser || '').toLowerCase();
    const currentUserRole = messageList.dataset.currentUserRole;
    const antiForgeryToken = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
    const connectionStatus = document.getElementById('messageConnectionStatus');

    if (!window.signalR) {
        connectionStatus.textContent = 'Live updates are unavailable. Reload the page to try again.';
        connectionStatus.hidden = false;
        return;
    }

    function addHiddenInput(form, name, value) {
        const input = document.createElement('input');
        input.type = 'hidden';
        input.name = name;
        input.value = value;
        form.append(input);
    }

    function addAntiForgeryToken(form) {
        if (antiForgeryToken) addHiddenInput(form, '__RequestVerificationToken', antiForgeryToken);
    }

    function createMessageElement(message) {
        const wrapper = document.createElement('div');
        wrapper.className = `ChatMessage ${message.author === 'Sales' ? 'FromSales' : 'FromDeveloper'}`;
        wrapper.dataset.messageId = message.id;

        const header = document.createElement('div');
        header.className = 'MessageHeader';
        const information = document.createElement('div');
        information.className = 'MessageInformation';

        const author = document.createElement('strong');
        author.textContent = message.author;
        const time = document.createElement('time');
        time.dateTime = message.sentAt;
        time.textContent = new Date(message.sentAt).toLocaleString(undefined, {
            day: '2-digit', month: 'short', year: 'numeric', hour: '2-digit', minute: '2-digit'
        });
        information.append(author, time);
        header.append(information);

        if (message.author.toLowerCase() === currentUser) {
            const form = document.createElement('form');
            form.action = messageList.dataset.deleteUrl;
            form.method = 'post';
            form.className = 'message-options';
            addHiddenInput(form, 'dealId', dealId);
            addHiddenInput(form, 'requirementId', requirementId);
            addHiddenInput(form, 'messageId', message.id);
            addAntiForgeryToken(form);

            const button = document.createElement('button');
            button.type = 'submit';
            button.className = 'DeleteMessage';
            button.title = 'Delete message';
            const icon = document.createElement('img');
            icon.src = '/images/trash.svg';
            icon.alt = 'Delete';
            button.append(icon);
            form.append(button);
            header.append(form);
        }

        const text = document.createElement('p');
        text.textContent = message.text;
        wrapper.append(header, text);

        if (message.requestedDeadline) {
            const deadlineStatus = document.createElement('p');
            deadlineStatus.textContent = message.deadlineAdapted ? 'Deadline adapted' : 'Deadline request pending';
            wrapper.append(deadlineStatus);

            if (!message.deadlineAdapted && currentUserRole === 'Sales') {
                const form = document.createElement('form');
                form.action = messageList.dataset.adaptUrl;
                form.method = 'post';
                addHiddenInput(form, 'dealId', dealId);
                addHiddenInput(form, 'requirementId', requirementId);
                addHiddenInput(form, 'messageId', message.id);
                addAntiForgeryToken(form);

                const button = document.createElement('button');
                button.type = 'submit';
                button.className = 'ModalBtn ModalSubmitBtn';
                button.textContent = 'Adapt';
                form.append(button);
                wrapper.append(form);
            }
        }

        return wrapper;
    }

    function removeEmptyMessage() {
        messageList.querySelector('.EmptyThread')?.remove();
    }

    function showConnectionError(error) {
        console.error('Realtime chat connection failed.', error);
        connectionStatus.textContent = 'Live updates are unavailable. Reload the page to try again.';
        connectionStatus.hidden = false;
    }

    const connection = new signalR.HubConnectionBuilder()
        .withUrl('/messageHub')
        .withAutomaticReconnect()
        .build();

    connection.on('MessageReceived', message => {
        if (message.requirementId !== requirementId || messageList.querySelector(`[data-message-id="${message.id}"]`)) return;
        removeEmptyMessage();
        messageList.append(createMessageElement(message));
        messageList.scrollTop = messageList.scrollHeight;
    });

    connection.on('MessageDeleted', messageId => {
        messageList.querySelector(`[data-message-id="${messageId}"]`)?.remove();
        if (!messageList.querySelector('.ChatMessage')) {
            const emptyMessage = document.createElement('p');
            emptyMessage.className = 'EmptyThread';
            emptyMessage.textContent = 'No messages yet for this requirement.';
            messageList.append(emptyMessage);
        }
    });

    connection.on('MessageUpdated', message => {
        const existingMessage = messageList.querySelector(`[data-message-id="${message.id}"]`);
        if (existingMessage) existingMessage.replaceWith(createMessageElement(message));
    });

    connection.onreconnected(() => connection.invoke('JoinRequirement', requirementId).catch(showConnectionError));

    connection.start()
        .then(() => connection.invoke('JoinRequirement', requirementId))
        .catch(showConnectionError);
})();
