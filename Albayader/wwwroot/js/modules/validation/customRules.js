export const registerCustomValidations = () => {
    // Date
    $.validator.addMethod('australianDate', value =>
        !value || /^(0?[1-9]|1[012])[- /.](0?[1-9]|[12][0-9]|3[01])[- /.](19|20)?[0-9]{2}$/.test(value),
        'Please use mm/dd/yyyy format'
    );

    // Numbers
    $.validator.addMethod('decimal', value =>
        !value || /^-?[0-9]{0,6}(\.[0-9]{1,7})?$/.test(value),
        'Invalid decimal format (max 6.7 digits)'
    );

    // File types
    $.validator.addMethod('imageAndDoc', value =>
        !value || /\.(jpg|gif|png|bmp|pdf|txt|docx?|xlsx?)$/i.test(value),
        'Only images/documents allowed'
    );

	$.validator.addMethod(
		"tinyint",
		function (value, element) {
			// put your own logic here, this is just a (crappy) example(10,4)
			if (value != '') {
				return value.match(/^(([0-1]?[0-9]?[0-9])|([2][0-4][0-9])|(25[0-5]))$/);
			} else {
				return true;
			}

		},
		"Please enter correct value from 0 -255"
	);
	// Smallint 
	$.validator.addMethod(
		"smallint",
		function (value, element) {
			// put your own logic here, this is just a (crappy) example
			if (value > -32768 && value < 32767 || value == '')
				return true;
			else
				return false
		},
		"Please enter smallint value."
	);
	// int 
	$.validator.addMethod(
		"int",
		function (value, element) {
			// put your own logic here, this is just a (crappy) example
			if (value > -9223372036854775808 && value < 9223372036854775807 || value == '')
				return true;
			else
				return false
		},
		"Please enter  int value."
	);
	// bit 
	$.validator.addMethod(
		"bit",
		function (value, element) {
			// put your own logic here, this is just a (crappy) example
			if (value == '0' || value == 1 || value == '')
				return true;
			else
				return false
		},
		"Please enter 0 or 1."
	);
	// file images 
	$.validator.addMethod(
		"images",
		function (value, element) {
			// put your own logic here, this is just a (crappy) example
			if (value.match(/\.(jpg)|(gif)|(png)|(bmp)|(eps)|(IFF)|(tga)|(tif)|(pdf)$/) || value == '')
				return true;
			else
				return false
		},
		"Sorry only images are allowed ."
	);
	// file rH 
	$.validator.addMethod(
		"rh",
		function (value, element) {
			// put your own logic here, this is just a (crappy) example
			if (value.match(/\.(rh)$/) || value == '')
				return true;
			else
				return false
		},
		"Sorry only rh file are allowed ."
	);
	// file rH 
	$.validator.addMethod(
		"imageAndDoc",
		function (value, element) {
			// put your own logic here, this is just a (crappy) example
			if (value.match(/\.(jpg)|(gif)|(png)|(bmp)|(eps)|(IFF)|(tga)|(tif)|(pdf)|(txt)|(doc)|(xsl)|(docx)|(xslx)$/) || value == '')
				return true;
			else
				return false
		},
		"Sorry only images and (pdf),(txt),(doc),(xsl),(docx),(xslx) file are allowed ."
	);


	$.validator.addMethod("greaterThan",
		function (value, element, params) {

			if (!/Invalid|NaN/.test(new Date(value))) {
				return new Date(value) > new Date($(params).val());
			}

			return isNaN(value) && isNaN($(params).val())
				|| (Number(value) > Number($(params).val()));
		}, 'Must be greater than {0}.');
};