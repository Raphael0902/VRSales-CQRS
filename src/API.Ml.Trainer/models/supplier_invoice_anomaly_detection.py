# In a real implementation, this would be a more sophisticated model.
# For now, we'll use a simple Isolation Forest model.
from sklearn.ensemble import IsolationForest
import numpy as np

# Sample data
X = np.array([
    [100], [120], [110], [130], [1000], [115], [125]
])

# Train the model
clf = IsolationForest(contamination=0.1)
clf.fit(X)

# In a real implementation, we would save the model to a file.
# For now, we'll just leave it in memory.
