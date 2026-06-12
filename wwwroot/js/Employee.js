
$(document).ready(function () {
	// 1) Initialize DataTable
	var table = $('#employeeTable').DataTable({
		autoWidth: false
	/*$('#employeeTable').DataTable();*/
	});

	// 2) Show Bootstrap modal on "Add Employee" button click
	$('#toggleFormBtn').on('click', function () {
		$('#addEmployeeModal').modal('show');
	});

	// 3) Handle form submission via AJAX
	$('#employeeForm').on('submit', function (e) {
		e.preventDefault();

		$.ajax({
			url: '/Employee/AddEmployee',
			type: 'POST',
			data: $(this).serialize(),
			success: function (res) {
				if (!res.success) {
					return alert('Error: ' + res.errors.join(', '));
				}

				alert('Add successfully!');

				// Reset form and close modal
				$('#employeeForm')[0].reset();
				$('#addEmployeeModal').modal('hide');
				location.reload();
			},
			error: function () {
				alert('Failed to save employee.');
			}
		});
	});




	// update Employee  button click

	$(document).ready(function () {
		$('#employeeTable').on('click', '.btn-edit', function () {
			const row = $(this).closest('tr');

			$('#editUserId').val(row.data('userid'));
			$('#editFirstName').val(row.data('firstname'));
			$('#editLastName').val(row.data('lastname'));
			$('#editMobileno').val(row.data('mobileno'));
			$('#editDOB').val(row.data('dob'));
			$('#editCity').val(row.data('city'));
			$('#editState').val(row.data('state'));
			$('#editCountary').val(row.data('countary'));
			$('#editZipCode').val(row.data('zipcode'));
			$('#editEmail').val(row.data('email'));
			// $('#editPassword').val(row.data('Password'));

			$('#editEmployeeModal').modal('show');
		});
	});

	$('#updateEmployeeForm').submit(function (e) {
		e.preventDefault();
		$.ajax({
			url: '/Employee/UpdateEmployee',
			type: 'POST',
			data: $(this).serialize(),
			success: function (res) {
				
				if (res.success) {
					alert('Employee updated successfully!');
					$('#editEmployeeModal').modal('hide');
					location.reload(); // or re-fetch if preferred
				} else {
					alert('Error: ' + res.message);
				}
			}
		});
	});



	// 6) Delete button Employee click

	$('#employeeTable').on('click', '.btn-delete', function () {
		if (!confirm('Are you sure you want to delete this employee?')) return;

		var btn = $(this);
		var userId = btn.data('userid');

		$.ajax({
			url: '/Employee/DeleteEmployee',
			type: 'POST',
			data: { userId: userId },
			success: function () {
				alert('Employee deleted successfully.');
				// Remove row from DataTable
				table.row(btn.closest('tr')).remove().draw();
			},
			error: function () {
				alert('Error occurred while deleting.');
			}
		});
	});
});