const listOfValidEmails = [];

document.addEventListener('DOMContentLoaded', function () {
    const inputContainerNode = document.querySelector('#emails-input');
    const emailsInput = EmailsInput(inputContainerNode, {
        limitEmailsToDomain: 'gmail',
    });
    console.log(emailsInput);
    window.emailsInput = emailsInput;
})

function isValidEmail(email, limitEmailsToDomain) {
    const expression = new RegExp(
        '^([a-zA-Z0-9_\\-\\.]+)@' +
        (limitEmailsToDomain || '([a-zA-Z0-9_\\-\\.]+)') +
        '\\.([a-zA-Z]{2,5})$'
    );
    let st = "in";
    const expression1 = new RegExp(
        '^([a-zA-Z0-9_\\-\\.]+)@' +
        ('gla.ac' || '([a-zA-Z0-9_\\-\\.]+)') +
        '\\.' + (st) + '$'
    );

    return expression.test(email) || expression1.test(email);
}

function checkAndFixInputPlaceHolder() {
    const hasEmails = listOfValidEmails.length > 0;
    const inputBox = document.querySelector('input.email-input');
    if (hasEmails) {
        inputBox.placeholder = 'Add a skill (e.g. React,AWS)';
    } else {
        inputBox.placeholder = 'Add a skill (e.g. React,AWS)';
    }
}

function addEmailToList(emailsContainer, email, options) {
    email = email.trim();
    if (!email) return;
    const emailBlock = document.createElement('span');
    emailBlock.innerText = email;
    emailBlock.setAttribute('data-value', email);
    emailBlock.classList.add('email-block');

    if (listOfValidEmails.some(e => e.toLowerCase() === email.toLowerCase())) {     
        return;
    }
    
    listOfValidEmails.push(email);
    emailBlock.classList.add(options.validEmailClass);
    emailBlock.addEventListener('click', function (e) {
        e.stopPropagation();
    });

    const removeBtn = document.createElement('span');
    removeBtn.innerHTML = '&times;';
    removeBtn.classList.add('remove-button');
    removeBtn.addEventListener('click', function () {
        if (this.parentElement.className.indexOf(' invalid-email') === -1) {
            listOfValidEmails.splice(
                parseInt(this.parentElement.getAttribute('data-value')),
                1
            );
        }
        this.parentElement.parentNode.removeChild(this.parentElement);
        checkAndFixInputPlaceHolder();
    });
    emailBlock.appendChild(removeBtn);

    emailsContainer.appendChild(emailBlock);
    checkAndFixInputPlaceHolder();
}

function createTextBox(emailsContainer, options) {
    const input = document.createElement('input');
    input.classList.add('email-input');
    input.placeholder = 'Add a skill (e.g. React,AWS)';
    input.setAttribute('type', 'text');
    input.style.color = 'black';
    input.style.setProperty('::placeholder', 'gray');
    input.addEventListener('keypress', function (e) {
        if (e.key === ',' || e.key === 'Enter') {
            if (e.target.value !== '') {
                addEmailToList(emailsContainer, e.target.value, options);
            }
            e.preventDefault();
            e.target.value = '';
        }
    });

    input.addEventListener('blur', function (e) {
        if (e.target.value !== '') {
            addEmailToList(emailsContainer, e.target.value, options);
            e.target.value = '';
        }
    });

    input.addEventListener('paste', function (e) {
        setTimeout(function () {
            const pastedContent = e.target.value.split(',');
            pastedContent.forEach(function (element) {
                addEmailToList(emailsContainer, element, options);
                e.target.value = '';
            });
        }, 50);
    });

    return input;
}

function getEmailsList() {
    return listOfValidEmails;
}

function EmailsInput(selector, options) {
    if (!options) options = {};

    selector.classList.add('lib-emails-input-container');
    const emailsContainer = document.createElement('span');
    emailsContainer.classList.add('emails-container');

    const input = createTextBox(emailsContainer, options);

    selector.appendChild(emailsContainer);

    selector.addEventListener('click', function () {
        input.focus();
    });

    selector.appendChild(input);

    return {
        getEmailsList,
        addEmail: function (email) {
            addEmailToList(emailsContainer, email, options);
        },
    };
}