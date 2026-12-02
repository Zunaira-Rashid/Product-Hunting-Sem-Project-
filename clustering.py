# =============================================================================
# Smart Hunt: Data-Driven Product Hunting and Market Intelligence System
# Module 4.3 — Niche Clustering using K-Means
# Author  : [Your Name]
# =============================================================================
#
# PURPOSE
# -------
# This script groups products into niches (clusters) using K-Means clustering.
# Each cluster represents a market niche with similar characteristics.
# After clustering, each niche is labelled automatically based on its properties
# so sellers can quickly understand what kind of products are in each niche.
#
# FEATURES USED FOR CLUSTERING
# -----------------------------
#   1. discounted_price      — price level of the product
#   2. profit_margin_pct     — how profitable the product is
#   3. demand_score          — how much demand the product has
#   4. competition_score     — how crowded the category is
#   5. rating                — customer satisfaction
#   6. winning_score         — overall product score
#
# WHY K-MEANS?
# ------------
# K-Means is simple, fast, and works well for numerical data.
# It groups products by minimizing the distance between products
# in the same cluster. This is a standard technique in Data Science.
#
# HOW TO RUN
# ----------
#   python src/clustering.py
#
# OUTPUT
# ------
#   data/processed/clustered_products.csv   — dataset with cluster labels
#   outputs/charts/16 to 21                 — clustering charts
#   outputs/clustering_report.txt           — full clustering report
# =============================================================================

import os
import warnings
warnings.filterwarnings("ignore")

import numpy as np
import pandas as pd
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
import matplotlib.patches as mpatches
import seaborn as sns

from sklearn.cluster import KMeans
from sklearn.preprocessing import StandardScaler
from sklearn.decomposition import PCA
from sklearn.metrics import silhouette_score, davies_bouldin_score

# ---------------------------------------------------------------------------
# 0.  FILE PATHS
# ---------------------------------------------------------------------------

PROJECT_ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

INPUT_CSV   = os.path.join(PROJECT_ROOT, "data", "processed", "scored_products.csv")
OUTPUT_CSV  = os.path.join(PROJECT_ROOT, "data", "processed", "clustered_products.csv")
CHARTS_DIR  = os.path.join(PROJECT_ROOT, "outputs", "charts")
REPORT_FILE = os.path.join(PROJECT_ROOT, "outputs", "clustering_report.txt")

os.makedirs(CHARTS_DIR, exist_ok=True)

# ---------------------------------------------------------------------------
# 1.  LOAD DATA
# ---------------------------------------------------------------------------

print("\n" + "=" * 70)
print("  Smart Hunt — Module 4.3: Niche Clustering")
print("=" * 70)

if not os.path.isfile(INPUT_CSV):
    raise FileNotFoundError(
        f"\n[ERROR] Scored dataset not found at:\n  {INPUT_CSV}\n"
        "Please run winning_score.py first."
    )

df = pd.read_csv(INPUT_CSV)
print(f"\n[1] Loaded dataset: {df.shape[0]} rows x {df.shape[1]} columns")

# ---------------------------------------------------------------------------
# 2.  SELECT FEATURES FOR CLUSTERING
# ---------------------------------------------------------------------------

# These 6 features best describe a product's market position
FEATURES = [
    "discounted_price",
    "profit_margin_pct",
    "demand_score",
    "competition_score",
    "rating",
    "winning_score"
]

print(f"\n[2] Features selected for clustering:")
for f in FEATURES:
    print(f"      - {f}")

# Drop rows where any feature is missing
df_cluster = df[FEATURES].copy()
missing_before = df_cluster.isnull().sum().sum()
df_cluster = df_cluster.dropna()
df_valid   = df.loc[df_cluster.index].copy()   # matching rows from full df

print(f"\n    Rows before dropping NaN : {len(df)}")
print(f"    Rows after  dropping NaN : {len(df_valid)}")
print(f"    Rows dropped             : {missing_before}")

# ---------------------------------------------------------------------------
# 3.  STANDARDIZE FEATURES (very important for K-Means)
# ---------------------------------------------------------------------------
# K-Means uses distance. If one feature has values 0-10000 and another 0-1,
# the large feature will dominate. Standardization fixes this.
# StandardScaler transforms each feature to mean=0, std=1.

scaler = StandardScaler()
X_scaled = scaler.fit_transform(df_cluster)

print(f"\n[3] Features standardized using StandardScaler (mean=0, std=1).")

# ---------------------------------------------------------------------------
# 4.  FIND BEST NUMBER OF CLUSTERS — ELBOW METHOD + SILHOUETTE SCORE
# ---------------------------------------------------------------------------

print("\n[4] Finding best number of clusters (K=2 to K=10) ...")

inertia_values    = []   # sum of squared distances to cluster center (elbow)
silhouette_values = []   # how well separated clusters are (higher = better)
k_range = range(2, 11)

for k in k_range:
    km = KMeans(n_clusters=k, random_state=42, n_init=10)
    labels = km.fit_predict(X_scaled)
    inertia_values.append(km.inertia_)
    sil = silhouette_score(X_scaled, labels)
    silhouette_values.append(sil)
    print(f"    K={k}  |  Inertia: {km.inertia_:,.0f}  |  Silhouette: {sil:.4f}")

# Choose K with best silhouette score
best_k_index = silhouette_values.index(max(silhouette_values))
best_k       = list(k_range)[best_k_index]

print(f"\n    ✔ Best K by Silhouette Score: K={best_k} "
      f"(score={max(silhouette_values):.4f})")

# ---------------------------------------------------------------------------
# 5.  CHART 16 — ELBOW CURVE
# ---------------------------------------------------------------------------

sns.set_theme(style="whitegrid")
plt.rcParams.update({"figure.dpi": 120, "figure.figsize": (10, 5)})

def save_chart(filename):
    path = os.path.join(CHARTS_DIR, filename)
    plt.tight_layout()
    plt.savefig(path)
    plt.close()
    print(f"    ✔ Saved: outputs/charts/{filename}")

fig, axes = plt.subplots(1, 2, figsize=(14, 5))

# Elbow curve
axes[0].plot(list(k_range), inertia_values, "bo-", linewidth=2, markersize=7)
axes[0].axvline(best_k, color="red", linestyle="--", label=f"Best K={best_k}")
axes[0].set_title("Elbow Method — Inertia vs K")
axes[0].set_xlabel("Number of Clusters (K)")
axes[0].set_ylabel("Inertia (Sum of Squared Distances)")
axes[0].legend()

# Silhouette curve
axes[1].plot(list(k_range), silhouette_values, "gs-", linewidth=2, markersize=7)
axes[1].axvline(best_k, color="red", linestyle="--", label=f"Best K={best_k}")
axes[1].set_title("Silhouette Score vs K")
axes[1].set_xlabel("Number of Clusters (K)")
axes[1].set_ylabel("Silhouette Score (higher = better)")
axes[1].legend()

save_chart("16_elbow_and_silhouette.png")

# ---------------------------------------------------------------------------
# 6.  FINAL K-MEANS WITH BEST K
# ---------------------------------------------------------------------------

print(f"\n[5] Running final K-Means with K={best_k} ...")

kmeans_final = KMeans(n_clusters=best_k, random_state=42, n_init=10)
df_valid["cluster"] = kmeans_final.fit_predict(X_scaled)

# Evaluate final model
final_silhouette = silhouette_score(X_scaled, df_valid["cluster"])
final_db_score   = davies_bouldin_score(X_scaled, df_valid["cluster"])

print(f"    ✔ Final Silhouette Score  : {final_silhouette:.4f}  (closer to 1.0 = better)")
print(f"    ✔ Davies-Bouldin Score    : {final_db_score:.4f}   (closer to 0.0 = better)")

# ---------------------------------------------------------------------------
# 7.  AUTO-LABEL EACH CLUSTER (niche names)
# ---------------------------------------------------------------------------
# We calculate the mean of key indicators per cluster and assign a label
# based on which indicators are high or low compared to overall average.

print(f"\n[6] Labelling clusters as niches ...")

# Mean values per cluster for key indicators
cluster_profiles = df_valid.groupby("cluster")[
    ["profit_margin_pct", "demand_score", "competition_score",
     "rating", "winning_score", "discounted_price"]
].mean().round(3)

# Global averages for comparison
global_margin      = df_valid["profit_margin_pct"].mean()
global_demand      = df_valid["demand_score"].mean()
global_competition = df_valid["competition_score"].mean()
global_rating      = df_valid["rating"].mean()
global_price       = df_valid["discounted_price"].mean()

niche_labels = {}

for cluster_id, row in cluster_profiles.iterrows():
    high_margin      = row["profit_margin_pct"]  > global_margin
    high_demand      = row["demand_score"]        > global_demand
    low_competition  = row["competition_score"]   > global_competition   # inverted: higher = less competition
    high_rating      = row["rating"]              > global_rating
    high_price       = row["discounted_price"]    > global_price

    # Rule-based labelling
    if high_margin and high_demand and low_competition:
        label = "Golden Niche"           # best of everything
    elif high_margin and low_competition and not high_demand:
        label = "High Margin Low Competition"
    elif high_demand and not high_margin:
        label = "High Demand Low Margin"
    elif high_price and high_margin:
        label = "Premium Products"
    elif not high_margin and not high_demand:
        label = "Weak Niche"             # not recommended
    elif high_rating and high_demand:
        label = "Customer Favourite"
    else:
        label = f"Mixed Niche {cluster_id + 1}"

    niche_labels[cluster_id] = label
    print(f"    Cluster {cluster_id} → '{label}'")
    print(f"             Margin: {row['profit_margin_pct']:.1f}%  "
          f"Demand: {row['demand_score']:.3f}  "
          f"Competition: {row['competition_score']:.3f}  "
          f"Rating: {row['rating']:.2f}  "
          f"Avg Price: Rs.{row['discounted_price']:.0f}")

# Map labels back to the dataframe
df_valid["niche_label"] = df_valid["cluster"].map(niche_labels)

# ---------------------------------------------------------------------------
# 8.  CHART 17 — PCA 2D SCATTER PLOT OF CLUSTERS
# ---------------------------------------------------------------------------
# PCA reduces 6 features to 2 dimensions so we can plot them on a 2D chart.
# This is only for visualization — the actual clustering used all 6 features.

print("\n[7] Generating clustering charts ...")

pca = PCA(n_components=2, random_state=42)
X_pca = pca.fit_transform(X_scaled)

df_valid["pca_x"] = X_pca[:, 0]
df_valid["pca_y"] = X_pca[:, 1]

explained = pca.explained_variance_ratio_ * 100

fig, ax = plt.subplots(figsize=(11, 7))
palette = sns.color_palette("tab10", best_k)

for cid in sorted(df_valid["cluster"].unique()):
    mask = df_valid["cluster"] == cid
    ax.scatter(
        df_valid.loc[mask, "pca_x"],
        df_valid.loc[mask, "pca_y"],
        s=25, alpha=0.6,
        color=palette[cid],
        label=f"Cluster {cid}: {niche_labels[cid]}"
    )

ax.set_title(f"K-Means Clusters Visualized in 2D (PCA)\n"
             f"PCA explains {explained[0]:.1f}% + {explained[1]:.1f}% = "
             f"{explained.sum():.1f}% of variance")
ax.set_xlabel(f"PCA Component 1 ({explained[0]:.1f}% variance)")
ax.set_ylabel(f"PCA Component 2 ({explained[1]:.1f}% variance)")
ax.legend(loc="upper right", fontsize=9)
save_chart("17_pca_cluster_scatter.png")

# ---------------------------------------------------------------------------
# 9.  CHART 18 — CLUSTER SIZES (Bar Chart)
# ---------------------------------------------------------------------------

fig, ax = plt.subplots(figsize=(10, 5))
cluster_sizes = df_valid["niche_label"].value_counts()
bars = ax.bar(cluster_sizes.index, cluster_sizes.values,
              color=palette[:len(cluster_sizes)])
ax.set_title("Number of Products per Niche (Cluster Size)")
ax.set_xlabel("Niche")
ax.set_ylabel("Number of Products")
ax.tick_params(axis="x", rotation=25)
for bar, val in zip(bars, cluster_sizes.values):
    ax.text(bar.get_x() + bar.get_width() / 2, bar.get_height() + 2,
            str(val), ha="center", va="bottom", fontsize=10)
save_chart("18_cluster_sizes.png")

# ---------------------------------------------------------------------------
# 10. CHART 19 — RADAR / SPIDER CHART — Cluster Profiles
# ---------------------------------------------------------------------------

radar_features = ["profit_margin_pct", "demand_score",
                  "competition_score", "rating", "winning_score"]

# Normalize radar values to 0-1 for fair comparison
radar_profiles = cluster_profiles[radar_features].copy()
for col in radar_features:
    col_min = radar_profiles[col].min()
    col_max = radar_profiles[col].max()
    if col_max != col_min:
        radar_profiles[col] = (radar_profiles[col] - col_min) / (col_max - col_min)
    else:
        radar_profiles[col] = 0.5

labels_radar = ["Profit Margin", "Demand", "Low Competition", "Rating", "Win Score"]
num_vars = len(labels_radar)
angles = np.linspace(0, 2 * np.pi, num_vars, endpoint=False).tolist()
angles += angles[:1]   # close the polygon

fig, ax = plt.subplots(figsize=(8, 8), subplot_kw=dict(polar=True))

for i, (cluster_id, row) in enumerate(radar_profiles.iterrows()):
    values = row.tolist() + [row.tolist()[0]]   # close polygon
    ax.plot(angles, values, "o-", linewidth=2,
            color=palette[i], label=f"Cluster {cluster_id}: {niche_labels[cluster_id]}")
    ax.fill(angles, values, alpha=0.1, color=palette[i])

ax.set_thetagrids(np.degrees(angles[:-1]), labels_radar)
ax.set_ylim(0, 1)
ax.set_title("Cluster Profile Radar Chart\n(normalized 0–1)", pad=20, fontsize=13)
ax.legend(loc="upper right", bbox_to_anchor=(1.35, 1.1), fontsize=9)
save_chart("19_cluster_radar_chart.png")

# ---------------------------------------------------------------------------
# 11. CHART 20 — BOX PLOTS: Winning Score per Niche
# ---------------------------------------------------------------------------

fig, ax = plt.subplots(figsize=(11, 6))
niche_order = df_valid.groupby("niche_label")["winning_score"].median().sort_values(ascending=False).index
sns.boxplot(data=df_valid, x="niche_label", y="winning_score",
            order=niche_order, palette="Set2", ax=ax,
            hue="niche_label", legend=False)
ax.set_title("Winning Score Distribution per Niche")
ax.set_xlabel("Niche")
ax.set_ylabel("Winning Score (0–100)")
ax.tick_params(axis="x", rotation=25)
save_chart("20_winning_score_per_niche.png")

# ---------------------------------------------------------------------------
# 12. CHART 21 — SCATTER: Profit Margin vs Demand, colored by Niche
# ---------------------------------------------------------------------------

fig, ax = plt.subplots(figsize=(11, 7))
for cid in sorted(df_valid["cluster"].unique()):
    mask = df_valid["cluster"] == cid
    ax.scatter(
        df_valid.loc[mask, "profit_margin_pct"],
        df_valid.loc[mask, "demand_score"],
        s=30, alpha=0.6,
        color=palette[cid],
        label=f"Cluster {cid}: {niche_labels[cid]}"
    )
ax.set_title("Profit Margin vs Demand Score — Coloured by Niche")
ax.set_xlabel("Profit Margin (%)")
ax.set_ylabel("Demand Score (0–1)")
ax.legend(fontsize=9)
ax.axhline(global_demand, color="gray", linestyle="--", alpha=0.5, label="Avg Demand")
ax.axvline(global_margin, color="gray", linestyle=":",  alpha=0.5, label="Avg Margin")
save_chart("21_margin_vs_demand_by_niche.png")

# ---------------------------------------------------------------------------
# 13. SAVE CLUSTERED DATASET
# ---------------------------------------------------------------------------

# Merge cluster info back into full df (rows that had NaN get cluster = -1)
df["cluster"]     = -1
df["niche_label"] = "Unclustered"
df.loc[df_valid.index, "cluster"]     = df_valid["cluster"]
df.loc[df_valid.index, "niche_label"] = df_valid["niche_label"]
df.loc[df_valid.index, "pca_x"]       = df_valid["pca_x"]
df.loc[df_valid.index, "pca_y"]       = df_valid["pca_y"]

df.to_csv(OUTPUT_CSV, index=False, encoding="utf-8-sig")
print(f"\n[8] Clustered dataset saved to:")
print(f"    {OUTPUT_CSV}")
print(f"    Shape: {df.shape[0]} rows x {df.shape[1]} columns")

# ---------------------------------------------------------------------------
# 14. WRITE CLUSTERING REPORT
# ---------------------------------------------------------------------------

report = []
report.append("=" * 70)
report.append("  SMART HUNT — Module 4.3: Niche Clustering Report")
report.append("=" * 70)

report.append("\n\n  ALGORITHM")
report.append("  " + "-" * 40)
report.append("  Algorithm  : K-Means Clustering")
report.append("  Library    : scikit-learn (sklearn.cluster.KMeans)")
report.append(f"  Best K     : {best_k} clusters")
report.append("  Random seed: 42 (reproducible)")
report.append("  Scaling    : StandardScaler (mean=0, std=1)")

report.append("\n\n  FEATURES USED")
report.append("  " + "-" * 40)
for f in FEATURES:
    report.append(f"  - {f}")

report.append("\n\n  K SELECTION — RESULTS")
report.append("  " + "-" * 40)
report.append(f"  {'K':>3}  {'Inertia':>12}  {'Silhouette':>12}")
report.append(f"  {'-'*3}  {'-'*12}  {'-'*12}")
for k, iner, sil in zip(k_range, inertia_values, silhouette_values):
    best_marker = " ← BEST" if k == best_k else ""
    report.append(f"  {k:>3}  {iner:>12,.0f}  {sil:>12.4f}{best_marker}")

report.append("\n\n  FINAL MODEL EVALUATION")
report.append("  " + "-" * 40)
report.append(f"  Silhouette Score  : {final_silhouette:.4f}  (range -1 to 1; closer to 1 = better)")
report.append(f"  Davies-Bouldin    : {final_db_score:.4f}  (range 0+; closer to 0 = better)")

report.append("\n\n  CLUSTER PROFILES")
report.append("  " + "-" * 40)
for cluster_id, row in cluster_profiles.iterrows():
    count = (df_valid["cluster"] == cluster_id).sum()
    report.append(f"\n  Cluster {cluster_id} — '{niche_labels[cluster_id]}'")
    report.append(f"    Products         : {count}")
    report.append(f"    Avg Price        : Rs. {row['discounted_price']:.2f}")
    report.append(f"    Avg Margin       : {row['profit_margin_pct']:.2f}%")
    report.append(f"    Avg Demand Score : {row['demand_score']:.4f}")
    report.append(f"    Avg Competition  : {row['competition_score']:.4f}")
    report.append(f"    Avg Rating       : {row['rating']:.2f}")
    report.append(f"    Avg Win Score    : {row['winning_score']:.2f}")

report.append("\n\n  NICHE LABEL RULES")
report.append("  " + "-" * 40)
report.append("  Labels assigned by comparing cluster means to global averages:")
report.append("  Golden Niche            : high margin + high demand + low competition")
report.append("  High Margin Low Comp.   : high margin + low competition + low demand")
report.append("  High Demand Low Margin  : high demand + low margin")
report.append("  Premium Products        : high price + high margin")
report.append("  Customer Favourite      : high rating + high demand")
report.append("  Weak Niche              : low margin + low demand (avoid)")
report.append("  Mixed Niche             : no clear dominant pattern")

report.append("\n\n  CHARTS GENERATED (Module 4.3)")
report.append("  " + "-" * 40)
charts43 = [
    "16_elbow_and_silhouette.png   — Elbow curve + Silhouette score vs K",
    "17_pca_cluster_scatter.png    — 2D PCA scatter coloured by cluster",
    "18_cluster_sizes.png          — Bar chart: products per niche",
    "19_cluster_radar_chart.png    — Radar chart: cluster profiles",
    "20_winning_score_per_niche.png — Boxplot: winning score per niche",
    "21_margin_vs_demand_by_niche.png — Scatter: margin vs demand by niche",
]
for c in charts43:
    report.append(f"  {c}")

report.append("\n\n  PCA VARIANCE EXPLAINED")
report.append("  " + "-" * 40)
report.append(f"  Component 1 : {explained[0]:.2f}%")
report.append(f"  Component 2 : {explained[1]:.2f}%")
report.append(f"  Total       : {explained.sum():.2f}%")
report.append("  (PCA used only for visualization, not for clustering)")

report.append("\n\n" + "=" * 70)
report.append("  END OF CLUSTERING REPORT")
report.append("=" * 70 + "\n")

with open(REPORT_FILE, "w", encoding="utf-8") as f:
    f.write("\n".join(report))

print(f"    ✔ Saved: outputs/clustering_report.txt")

# ---------------------------------------------------------------------------
# DONE
# ---------------------------------------------------------------------------
print("\n" + "=" * 70)
print("  Module 4.3 Niche Clustering complete.")
print(f"  Clustered CSV  →  data/processed/clustered_products.csv")
print(f"  6 charts       →  outputs/charts/16 to 21")
print(f"  Report         →  outputs/clustering_report.txt")
print("=" * 70 + "\n")
