const fs = require('fs');

// Try using textract or other methods
const { exec } = require('child_process');

// Install and use mammoth for .doc files
exec('npm install mammoth', (error) => {
    if (error) {
        console.error('Error installing mammoth:', error);
        return;
    }
    
    const mammoth = require('mammoth');
    
    mammoth.extractRawText({path: '/vercel/sandbox/uploads/قواعد_البيانات_الموزعة_Distributed_Data_Base.doc'})
        .then(result => {
            console.log(result.value);
        })
        .catch(err => {
            console.error('Error:', err);
        });
});
