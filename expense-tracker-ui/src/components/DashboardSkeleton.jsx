export default function DashboardSkeleton() {
  return (
    <div className="fade">
      <div style={{ display: "flex", gap: 20 }}>
        <div className="card" style={{ height: 100, flex: 1 }} />
        <div className="card" style={{ height: 100, flex: 1 }} />
      </div>

      <div className="card" style={{ height: 300, marginTop: 30 }} />
      <div className="card" style={{ height: 200, marginTop: 30 }} />
    </div>
  );
}
