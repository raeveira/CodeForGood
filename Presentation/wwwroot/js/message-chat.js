(function () {
    const messageList = document.querySelector('.MessageList[data-requirement-id]');
    if (!messageList) return;

    const requirementId = messageList.dataset.requirementId;
    const dealId = messageList.dataset.dealId;
    const currentUser = (messageList.dataset.currentUser || '').toLowerCase();
    const currentUserRole = messageList.dataset.currentUserRole;
    const antiForgeryToken = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
    const connectionStatus = document.getElementById('messageConnectionStatus');
    const historyStatus = document.getElementById('messageHistoryStatus');
    let hasOlderMessages = messageList.dataset.hasOlderMessages === 'true';
    let loadingOlderMessages = false;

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
        wrapper.className = `ChatMessage ${message.author.toLowerCase() === 'sales' ? 'FromSales' : 'FromDeveloper'}`;
        wrapper.dataset.messageId = message.id;
        wrapper.dataset.sentAt = message.sentAt;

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

    function showHistoryError(error) {
        console.error('Unable to load older messages.', error);
        historyStatus.textContent = 'Older messages could not be loaded. Scroll up to retry.';
        historyStatus.hidden = false;
    }

    async function loadOlderMessages() {
        if (loadingOlderMessages || !hasOlderMessages) return 0;

        const oldestMessage = messageList.querySelector('.ChatMessage');
        if (!oldestMessage) return 0;

        loadingOlderMessages = true;
        historyStatus.textContent = 'Loading older messages...';
        historyStatus.hidden = false;
        try {
            const url = new URL(messageList.dataset.historyUrl, window.location.href);
            url.searchParams.set('requirementId', requirementId);
            url.searchParams.set('beforeSentAt', oldestMessage.dataset.sentAt);
            url.searchParams.set('beforeMessageId', oldestMessage.dataset.messageId);

            const response = await fetch(url, {
                headers: { Accept: 'application/json' },
                credentials: 'same-origin'
            });
            if (!response.ok) throw new Error(`Loading older messages failed with status ${response.status}.`);

            const page = await response.json();
            if (!Array.isArray(page.messages) || typeof page.hasMore !== 'boolean') {
                throw new Error('The server returned an invalid message page.');
            }

            const previousHeight = messageList.scrollHeight;
            const previousScrollTop = messageList.scrollTop;
            const fragment = document.createDocumentFragment();
            for (const message of page.messages.slice().reverse()) {
                if (!messageList.querySelector(`[data-message-id="${message.id}"]`)) {
                    fragment.append(createMessageElement(message));
                }
            }

            removeEmptyMessage();
            const firstMessage = messageList.querySelector('.ChatMessage');
            if (firstMessage) messageList.insertBefore(fragment, firstMessage);
            else messageList.append(fragment);

            hasOlderMessages = page.hasMore;
            messageList.dataset.hasOlderMessages = String(hasOlderMessages);
            messageList.scrollTop = previousScrollTop + messageList.scrollHeight - previousHeight;
            historyStatus.hidden = true;
            return page.messages.length;
        } finally {
            loadingOlderMessages = false;
        }
    }

    async function fillMessageViewport() {
        while (hasOlderMessages && messageList.scrollHeight <= messageList.clientHeight) {
            if (await loadOlderMessages() === 0) break;
        }
    }

    messageList.addEventListener('scroll', () => {
        if (messageList.scrollTop <= 80) loadOlderMessages().catch(showHistoryError);
    });
    messageList.scrollTop = messageList.scrollHeight;
    fillMessageViewport().catch(showHistoryError);

    if (!window.signalR) {
        showConnectionError(new Error('SignalR client library could not be loaded.'));
        return;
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
