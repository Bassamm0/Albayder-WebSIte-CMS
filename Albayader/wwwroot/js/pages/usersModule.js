import { deleteUser, getUserById } from '../services/userService.js';

$(document).ready(function () {

    const APIURL = $('#APIURI').val();
    const jtoken = $('#utoken').val();

    // Show delete modal
    $('body').on('click', '.deleteBtn', function () {
        const UserName = $(this).attr('UserName');
        const Userid = $(this).attr('Userid');
        $('#UserToDeleteName').html(UserName);
        $('#deletedUserId').val(Userid);
    });

    // Confirm delete
    $('body').on('click', '#DeleteUser', function () {
        const Userid = $("#deletedUserId").val();

        deleteUser(Userid, jtoken)
            .then(() => {
                $('#modal-delete').modal('hide');
                $(`.userHolder[Userid=${Userid}]`)
                    .animate({ background: 'yellow' }, 700)
                    .fadeOut(500, function () {
                        $(this).remove();
                    });
                toastr["success"]("User deleted successfully.");
            })
            .catch(error => {
                if (error.message.includes('401')) {
                    window.location.href = 'Index';
                } else {
                    alert('Error: something went wrong. Please try again later.');
                }
            });
    });

    // View user details
    $('body').on('click', '#ViewUser', function () {
        const UserId = $(this).attr('UserId');
        getUserById(UserId, jtoken, APIURL)
            .then(data => {
                const dateObject = moment(data.birthday, 'yyyy-mm-D').format('yyyy-mm-DD');
                const html = `
                    <li class="list-group-item"><img class="logoView" src="uploads/${data.pictureFileName}" /></li>
                    <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._First_Name}</span> ${data.firstName}</li>
                    <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Last_Name}:</span> ${data.lastname}</li>
                    <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Email}:</span> ${data.email}</li>
                    <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Mobile}:</span> ${data.mobile}</li>
                    <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Tel}:</span> ${data.telephone}</li>
                    <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Company}:</span> ${data.companyName}</li>
                    <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Branch}:</span> ${data.branchName}</li>
                    <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Country}:</span> ${data.residentContry}</li>
                    <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Nationality}:</span> ${data.nationalityName}</li>
                    <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._City}:</span> ${data.city}</li>
                    <li class="list-group-item"><span class='ViewDetailsTit'>${window.i18n?._Birthday}:</span> ${dateObject}</li>
                `;
                $('#UserDetails').html(html);
            })
            .catch(error => {
                console.error('Error fetching user:', error);
                alert('Could not fetch user details.');
            });
    });

});
