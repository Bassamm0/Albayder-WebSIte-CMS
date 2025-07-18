export function setupValidation() {
    $('#quoteForm').validate({
        rules: {
            ddBranch: { required: true },
            ddCompanies: { required: true },
        },
        errorElement: 'span',
        errorPlacement: (error, element) => {
            error.addClass('invalid-feedback');
            element.closest('.form-group').append(error);
        },
        highlight: (element) => $(element).addClass('is-invalid'),
        unhighlight: (element) => $(element).removeClass('is-invalid'),
    });

    $('#Savequote').on('click', function (e) {
        if ($('#uploadedfile').val() === '') {
            $('#uploadError').html('PDF quotation is required.');
            e.preventDefault();
            return;
        }
        const items = $('#itemsids').val().split(',').filter(x => x);
        if (items.length === 0) {
            $('#errorMessage').text("Please add at least one Item");
            return;
        }
        if ($("#quoteForm").valid()) {
            if ($("#logoFile")[0].files[0]) {
                $('#uploadError').html('Please upload or remove the selected file before saving.');
                e.preventDefault();
                return;
            }
            $('#quoteForm').submit();
        }
    });
}
