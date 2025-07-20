export const setupPreventiveFormValidation = () => {
  $('#preStartForm').validate({
    rules: {
      ddBranch: {
        required: true,
      },
    },
    errorElement: 'span',
    errorPlacement: (error, element) => {
      error.addClass('invalid-feedback');
      element.closest('.form-group').append(error);
    },
    highlight: (element) => {
      $(element).addClass('is-invalid');
    },
    unhighlight: (element) => {
      $(element).removeClass('is-invalid');
    }
  });
};
