
        $(document).ready(function () {
            // Select All functionality
            $('#selectAll').change(function () {
                $('.student-checkbox').prop('checked', this.checked);
                updateDeleteButton();
            });

        // Individual checkbox change
        $('.student-checkbox').change(function () {
                if (!this.checked) {
            $('#selectAll').prop('checked', false);
                } else {
                    // Check if all checkboxes are checked
                    var allChecked = $('.student-checkbox:checked').length === $('.student-checkbox').length;
        $('#selectAll').prop('checked', allChecked);
                }
        updateDeleteButton();
            });

        // Update delete button state
        function updateDeleteButton() {
                var hasSelection = $('.student-checkbox:checked').length > 0;
        $('#deleteSelected').prop('disabled', !hasSelection);
            }

        // Delete selected confirmation
        $('#deleteSelected').click(function () {
                var selectedCount = $('.student-checkbox:checked').length;
                if (selectedCount > 0) {
                    if (confirm(`Are you sure you want to delete ${selectedCount} student(s)?`)) {
            $('#deleteForm').submit();
                    }
                }
            });
        });
