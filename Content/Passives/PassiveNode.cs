namespace Eternia.Content.Passives
{
    // Minor  = a small "path" node (mostly affinity).
    // Notable = a hand-authored node with its own coded effect.
    // Keystone = a rare, build-defining node (usually with a trade-off).
    public enum PassiveKind
    {
        Minor,
        Notable,
        Keystone
    }

    public class PassiveNode
    {
        // How the node reads/renders. Hand-authored nodes default to Notable;
        // generated path nodes are Minor; designated capstones are Keystone.
        public PassiveKind Kind = PassiveKind.Notable;

        // =================================================
        // BASIC INFO
        // =================================================

        public string Name;

        public string Description;

        public int Cost;

        // =================================================
        // AFFINITY
        // =================================================

        public string AffinityType;

        public int AffinityAmount;

        // =================================================
        // REQUIREMENT
        // =================================================

        public string RequiredPassive;

        // =================================================
        // EXPLICIT SHAPE (2026-09-19: the Elementalist's fan)
        // =================================================
        // A branch is normally a lattice built from list order (PassiveRegistry.BuildTiers);
        // these three let a branch declare its own shape instead. Tier is the ring the node
        // sits on (0 = first, next to the hub); Requires is the exact set of nodes it needs,
        // and RequiresAny makes that set "any one of" instead of "all of" -- the merge after
        // a fan, where finishing ONE element is enough to go on. A branch uses explicit
        // shape when its first node has a Tier; PadBranchesTo continues it for the path
        // node and the keystone.
        public int Tier = -1;

        public string[] Requires;

        public bool RequiresAny;

        public bool HasExplicitShape => Tier >= 0;

        // =================================================
        // POSITION
        // =================================================

        public int X;

        public int Y;

        // =================================================
        // CONSTRUCTOR
        // =================================================

        public PassiveNode(
            string name,
            string description,
            int cost,
            string affinityType,
            int affinityAmount,
            string requiredPassive = "",
            int x = 0,
            int y = 0)
        {
            Name = name;

            Description = description;

            Cost = cost;

            AffinityType = affinityType;

            AffinityAmount = affinityAmount;

            RequiredPassive = requiredPassive;

            X = x;

            Y = y;
        }
    }
}