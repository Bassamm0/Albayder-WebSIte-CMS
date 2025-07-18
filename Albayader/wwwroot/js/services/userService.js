// Handles all user-related API requests

export function deleteUser(userId, token) {
    const url = `Users?handler=DeleteUser&id=${userId}`;
    return fetch(url, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json; charset=utf-8',
            RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
            Authorization: 'Bearer ' + token,
        },
        body: JSON.stringify({})
    })
        .then(response => {
            if (!response.ok) {
                if (response.status === 401) {
                    throw new Error('401 Unauthorized');
                }
                throw new Error('Failed to delete user');
            }
            return response;
        });
}

export function getUserById(userId, token, apiUrl) {
    const uri = `${apiUrl}User/getUserById`;
    return fetch(uri, {
        method: 'POST',
        headers: {
            'Accept': 'application/json',
            'Content-Type': 'application/json; charset=utf-8',
            RequestVerificationToken: $('input:hidden[name="__RequestVerificationToken"]').val(),
            Authorization: 'Bearer ' + token,
        },
        body: JSON.stringify({ id: parseInt(userId) })
    })
        .then(response => {
            if (!response.ok) throw new Error('Failed to retrieve user data');
            return response.json();
        });
}
