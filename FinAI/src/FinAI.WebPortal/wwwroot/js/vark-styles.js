// VARK Styles Management JavaScript

let currentStyleId = null;

// Open Create Modal
function openCreateModal() {
    console.log('✅ Opening create modal');
    currentStyleId = null;
    
    const modal = document.getElementById('varkStyleModal');
    if (!modal) {
        console.error('❌ Modal element not found!');
        alert('Error: Modal element not found');
        return;
    }
    
    document.getElementById('modalTitle').textContent = 'Add VARK Style';
    document.getElementById('varkStyleForm').reset();
    document.getElementById('styleId').value = '';
    modal.classList.add('show');
    
    console.log('✅ Modal opened successfully');
}

// Open Edit Modal
async function openEditModal(styleId) {
    console.log('✅ Opening edit modal for ID:', styleId);
    currentStyleId = styleId;
    
    const modal = document.getElementById('varkStyleModal');
    if (!modal) {
        console.error('❌ Modal element not found!');
        alert('Error: Modal element not found');
        return;
    }
    
    document.getElementById('modalTitle').textContent = 'Edit VARK Style';
    
    try {
        console.log('📡 Fetching VARK style data...');
        const response = await fetch(`/Admin/GetVARKStyle?id=${styleId}`);
        const result = await response.json();
        
        console.log('📥 API Response:', result);
        
        if (result.success && result.data) {
            const style = result.data;
            
            document.getElementById('styleId').value = style.styleId;
            document.getElementById('styleCode').value = style.styleCode;
            document.getElementById('styleName').value = style.styleName;
            document.getElementById('description').value = style.description || '';
            
            // Convert JSON arrays to text
            document.getElementById('learningTipsText').value = jsonArrayToText(style.learningTips);
            document.getElementById('weaknessesText').value = jsonArrayToText(style.weaknesses);
            document.getElementById('toolsText').value = jsonArrayToText(style.tools);
            document.getElementById('adviceText').value = jsonArrayToText(style.advice);
            
            modal.classList.add('show');
            console.log('✅ Modal opened and populated successfully');
        } else {
            console.error('❌ API returned error:', result.message);
            alert('Failed to load VARK style details: ' + (result.message || 'Unknown error'));
        }
    } catch (error) {
        console.error('❌ Error loading VARK style:', error);
        alert('Error loading VARK style: ' + error.message);
    }
}

// Close Modal
function closeModal() {
    console.log('🔒 Closing modal');
    const modal = document.getElementById('varkStyleModal');
    if (modal) {
        modal.classList.remove('show');
        currentStyleId = null;
    }
}

// Save VARK Style
async function saveVARKStyle(event) {
    event.preventDefault();
    console.log('💾 Saving VARK style...');
    
    const formData = {
        styleId: parseInt(document.getElementById('styleId').value) || 0,
        styleCode: document.getElementById('styleCode').value.trim().toUpperCase(),
        styleName: document.getElementById('styleName').value.trim(),
        description: document.getElementById('description').value.trim(),
        learningTipsText: document.getElementById('learningTipsText').value.trim(),
        weaknessesText: document.getElementById('weaknessesText').value.trim(),
        toolsText: document.getElementById('toolsText').value.trim(),
        adviceText: document.getElementById('adviceText').value.trim()
    };
    
    console.log('📤 Form data:', formData);
    
    // Validation
    if (!formData.styleCode || formData.styleCode.length !== 1) {
        alert('Style Code must be exactly 1 character (V, A, R, or K)');
        return;
    }
    
    if (!formData.styleName) {
        alert('Style Name is required');
        return;
    }
    
    const isEdit = formData.styleId > 0;
    const url = isEdit ? '/Admin/UpdateVARKStyle' : '/Admin/CreateVARKStyle';
    
    try {
        const response = await fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(formData)
        });
        
        const result = await response.json();
        console.log('📥 Save response:', result);
        
        if (result.success) {
            alert(result.message || (isEdit ? 'VARK style updated successfully!' : 'VARK style created successfully!'));
            closeModal();
            window.location.reload();
        } else {
            alert(result.message || 'Failed to save VARK style');
        }
    } catch (error) {
        console.error('❌ Error saving VARK style:', error);
        alert('Error saving VARK style: ' + error.message);
    }
}

// Delete VARK Style
async function deleteVARKStyle(styleId) {
    if (!confirm('Are you sure you want to delete this VARK style?')) {
        return;
    }
    
    console.log('🗑️ Deleting VARK style:', styleId);
    
    try {
        const response = await fetch('/Admin/DeleteVARKStyle', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ id: styleId })
        });
        
        const result = await response.json();
        console.log('📥 Delete response:', result);
        
        if (result.success) {
            alert(result.message || 'VARK style deleted successfully!');
            window.location.reload();
        } else {
            alert(result.message || 'Failed to delete VARK style');
        }
    } catch (error) {
        console.error('❌ Error deleting VARK style:', error);
        alert('Error deleting VARK style: ' + error.message);
    }
}

// Helper: Convert JSON array to text (one item per line)
function jsonArrayToText(jsonString) {
    if (!jsonString) return '';
    
    try {
        const array = JSON.parse(jsonString);
        return array.join('\n');
    } catch (error) {
        console.error('❌ Error parsing JSON:', error);
        return '';
    }
}

// Close modal when clicking outside
window.addEventListener('click', function(event) {
    const modal = document.getElementById('varkStyleModal');
    if (event.target === modal) {
        closeModal();
    }
});

// Close modal on Escape key
document.addEventListener('keydown', function(event) {
    if (event.key === 'Escape') {
        closeModal();
    }
});

// ✅ Debug: Log when script loads
console.log('✅ vark-styles.js loaded successfully');