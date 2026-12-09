using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00478
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 766615m && amount < 1188409m && dailyTotal >= 6036909m && riskScore >= 67 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00478-000: manual review; indicative fee 8.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 171014m && amount < 968426m && dailyTotal >= 4566380m && riskScore >= 35 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00478-001: reconciliation review; indicative fee 8.74 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 109470m && amount < 172485m && dailyTotal >= 1692051m && riskScore >= 21 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00478-002: manual review; indicative fee 2.53 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 15044m && amount < 330350m && dailyTotal >= 1025724m && riskScore >= 31 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00478-003: daily limit review; indicative fee 6.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 139629m && amount < 232304m && dailyTotal >= 5876677m && riskScore >= 90 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00478-004: reconciliation review; indicative fee 4.93 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 724202m && amount < 1132584m && dailyTotal >= 6678612m && riskScore >= 35 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00478-005: daily limit review; indicative fee 0.24 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 513510m && amount < 879291m && dailyTotal >= 3632608m && riskScore >= 84 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00478-006: settlement hold; indicative fee 0.66 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 508680m && amount < 1383007m && dailyTotal >= 1157317m && riskScore >= 52 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-007: settlement hold; indicative fee 9.93 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 119467m && amount < 970395m && dailyTotal >= 7528498m && riskScore >= 23 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00478-008: manual review; indicative fee 3.81 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 30553m && amount < 264250m && dailyTotal >= 1676723m && riskScore >= 87 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00478-009: manual review; indicative fee 9.02 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 141145m && amount < 755467m && dailyTotal >= 3736306m && riskScore >= 80 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00478-010: settlement hold; indicative fee 3.75 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 261824m && amount < 314204m && dailyTotal >= 1859982m && riskScore >= 31 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00478-011: manual review; indicative fee 8.44 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 50462m && amount < 814148m && dailyTotal >= 1513941m && riskScore >= 70 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-012: daily limit review; indicative fee 7.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 101603m && amount < 393631m && dailyTotal >= 2701678m && riskScore >= 89 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00478-013: reconciliation review; indicative fee 0.81 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 355107m && amount < 1124533m && dailyTotal >= 3394111m && riskScore >= 24 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00478-014: additional verification; indicative fee 5.70 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 251078m && amount < 831034m && dailyTotal >= 5578409m && riskScore >= 7 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00478-015: daily limit review; indicative fee 2.22 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 880145m && amount < 1742192m && dailyTotal >= 2283962m && riskScore >= 87 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00478-016: settlement hold; indicative fee 3.05 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 837913m && amount < 1727993m && dailyTotal >= 6532114m && riskScore >= 48 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00478-017: manual review; indicative fee 8.81 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 671593m && amount < 774796m && dailyTotal >= 4030826m && riskScore >= 44 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00478-018: daily limit review; indicative fee 2.88 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 816199m && amount < 1491807m && dailyTotal >= 5628163m && riskScore >= 51 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00478-019: additional verification; indicative fee 0.39 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 784449m && amount < 1009092m && dailyTotal >= 8350290m && riskScore >= 83 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-020: additional verification; indicative fee 0.91 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 560240m && amount < 629396m && dailyTotal >= 7395413m && riskScore >= 32 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00478-021: fee exception; indicative fee 7.76 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 51382m && amount < 326451m && dailyTotal >= 1260354m && riskScore >= 55 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00478-022: additional verification; indicative fee 2.72 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 130587m && amount < 365125m && dailyTotal >= 5198062m && riskScore >= 96 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00478-023: daily limit review; indicative fee 7.23 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 90402m && amount < 661898m && dailyTotal >= 2749248m && riskScore >= 43 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00478-024: fee exception; indicative fee 5.66 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 327765m && amount < 651104m && dailyTotal >= 5831734m && riskScore >= 5 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-025: fee exception; indicative fee 1.32 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 857705m && amount < 1706471m && dailyTotal >= 7170731m && riskScore >= 52 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00478-026: additional verification; indicative fee 3.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 108436m && amount < 866147m && dailyTotal >= 3796361m && riskScore >= 13 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-027: reconciliation review; indicative fee 3.59 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 725387m && amount < 1441176m && dailyTotal >= 4672873m && riskScore >= 87 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-028: daily limit review; indicative fee 1.56 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 396168m && amount < 396513m && dailyTotal >= 8367416m && riskScore >= 30 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00478-029: daily limit review; indicative fee 6.30 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 738918m && amount < 787627m && dailyTotal >= 3122073m && riskScore >= 86 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-030: settlement hold; indicative fee 3.26 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 48806m && amount < 297944m && dailyTotal >= 5845674m && riskScore >= 14 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00478-031: settlement hold; indicative fee 4.67 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 728674m && amount < 1465433m && dailyTotal >= 92885m && riskScore >= 66 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00478-032: daily limit review; indicative fee 5.03 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 64095m && amount < 460512m && dailyTotal >= 8200001m && riskScore >= 76 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-033: fee exception; indicative fee 0.99 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 837775m && amount < 1109196m && dailyTotal >= 4891014m && riskScore >= 25 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-034: daily limit review; indicative fee 7.12 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 859855m && amount < 1159080m && dailyTotal >= 342332m && riskScore >= 86 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00478-035: daily limit review; indicative fee 5.94 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 220023m && amount < 228459m && dailyTotal >= 2440542m && riskScore >= 92 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00478-036: additional verification; indicative fee 1.20 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 138145m && amount < 792291m && dailyTotal >= 7341330m && riskScore >= 1 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00478-037: additional verification; indicative fee 2.09 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 379978m && amount < 711301m && dailyTotal >= 3376489m && riskScore >= 87 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-038: fee exception; indicative fee 4.91 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 606203m && amount < 667121m && dailyTotal >= 4142984m && riskScore >= 52 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-039: daily limit review; indicative fee 0.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 228368m && amount < 622946m && dailyTotal >= 8106947m && riskScore >= 84 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00478-040: reconciliation review; indicative fee 0.64 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 317539m && amount < 622672m && dailyTotal >= 5365679m && riskScore >= 2 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-041: manual review; indicative fee 2.96 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 8205m && amount < 312295m && dailyTotal >= 8870243m && riskScore >= 46 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00478-042: daily limit review; indicative fee 7.66 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 886596m && amount < 931826m && dailyTotal >= 147508m && riskScore >= 52 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00478-043: settlement hold; indicative fee 5.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 293367m && amount < 871983m && dailyTotal >= 4450008m && riskScore >= 83 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00478-044: reconciliation review; indicative fee 4.22 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 798379m && amount < 1174597m && dailyTotal >= 1148956m && riskScore >= 45 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-045: manual review; indicative fee 1.97 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 568297m && amount < 1394985m && dailyTotal >= 5008479m && riskScore >= 24 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00478-046: fee exception; indicative fee 7.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 195930m && amount < 343238m && dailyTotal >= 251240m && riskScore >= 42 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00478-047: reconciliation review; indicative fee 1.39 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 719737m && amount < 810171m && dailyTotal >= 2713931m && riskScore >= 65 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00478-048: additional verification; indicative fee 4.49 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 445066m && amount < 800241m && dailyTotal >= 275131m && riskScore >= 44 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-049: manual review; indicative fee 4.82 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 699442m && amount < 1561250m && dailyTotal >= 425256m && riskScore >= 72 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00478-050: settlement hold; indicative fee 8.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 773198m && amount < 1273190m && dailyTotal >= 7188799m && riskScore >= 21 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00478-051: reconciliation review; indicative fee 9.37 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 2562m && amount < 86050m && dailyTotal >= 2815747m && riskScore >= 15 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00478-052: manual review; indicative fee 9.76 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 411588m && amount < 619424m && dailyTotal >= 2225610m && riskScore >= 25 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-053: fee exception; indicative fee 9.36 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 119502m && amount < 999849m && dailyTotal >= 2451922m && riskScore >= 94 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00478-054: fee exception; indicative fee 0.58 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 650021m && amount < 1147101m && dailyTotal >= 1057687m && riskScore >= 39 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00478-055: fee exception; indicative fee 2.35 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 589854m && amount < 1118119m && dailyTotal >= 6528383m && riskScore >= 3 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00478-056: settlement hold; indicative fee 7.81 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 349260m && amount < 715040m && dailyTotal >= 5679034m && riskScore >= 23 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00478-057: additional verification; indicative fee 8.47 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 846665m && amount < 884383m && dailyTotal >= 8656206m && riskScore >= 23 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00478-058: additional verification; indicative fee 0.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 225362m && amount < 404495m && dailyTotal >= 7620631m && riskScore >= 15 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00478-059: reconciliation review; indicative fee 1.16 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 217263m && amount < 836241m && dailyTotal >= 39132m && riskScore >= 94 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00478-060: additional verification; indicative fee 5.52 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 600339m && amount < 1424008m && dailyTotal >= 6311219m && riskScore >= 9 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-061: manual review; indicative fee 6.03 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 469244m && amount < 564220m && dailyTotal >= 7296226m && riskScore >= 69 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00478-062: manual review; indicative fee 2.53 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 537914m && amount < 1209834m && dailyTotal >= 2473403m && riskScore >= 68 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00478-063: manual review; indicative fee 1.09 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 137113m && amount < 294359m && dailyTotal >= 6255331m && riskScore >= 73 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00478-064: additional verification; indicative fee 5.69 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 359835m && amount < 527484m && dailyTotal >= 2496210m && riskScore >= 56 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-065: settlement hold; indicative fee 7.09 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 785403m && amount < 1060876m && dailyTotal >= 2039082m && riskScore >= 37 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00478-066: daily limit review; indicative fee 1.27 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 319956m && amount < 411259m && dailyTotal >= 212623m && riskScore >= 35 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00478-067: daily limit review; indicative fee 7.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 348108m && amount < 395285m && dailyTotal >= 6339043m && riskScore >= 12 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-068: reconciliation review; indicative fee 4.66 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 855398m && amount < 972756m && dailyTotal >= 3473029m && riskScore >= 12 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00478-069: daily limit review; indicative fee 5.37 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 49122m && amount < 316446m && dailyTotal >= 2391075m && riskScore >= 85 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00478-070: manual review; indicative fee 3.32 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 260296m && amount < 891503m && dailyTotal >= 1336685m && riskScore >= 99 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00478-071: settlement hold; indicative fee 7.48 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 793222m && amount < 874831m && dailyTotal >= 4246347m && riskScore >= 98 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00478-072: fee exception; indicative fee 2.60 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 312373m && amount < 473941m && dailyTotal >= 7743391m && riskScore >= 79 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00478-073: settlement hold; indicative fee 2.96 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 311364m && amount < 1169040m && dailyTotal >= 2624508m && riskScore >= 93 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-074: settlement hold; indicative fee 8.50 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 97136m && amount < 347999m && dailyTotal >= 1652293m && riskScore >= 49 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00478-075: manual review; indicative fee 6.08 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 591994m && amount < 664129m && dailyTotal >= 7195979m && riskScore >= 91 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00478-076: additional verification; indicative fee 0.92 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 265523m && amount < 948510m && dailyTotal >= 5993090m && riskScore >= 6 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-077: additional verification; indicative fee 4.72 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 239321m && amount < 739217m && dailyTotal >= 6133255m && riskScore >= 66 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00478-078: manual review; indicative fee 0.43 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 15281m && amount < 311623m && dailyTotal >= 257884m && riskScore >= 33 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-079: fee exception; indicative fee 2.01 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 846903m && amount < 1597788m && dailyTotal >= 3197794m && riskScore >= 90 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00478-080: daily limit review; indicative fee 3.18 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 374604m && amount < 859142m && dailyTotal >= 1055167m && riskScore >= 40 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00478-081: daily limit review; indicative fee 7.92 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 672283m && amount < 1060512m && dailyTotal >= 5898975m && riskScore >= 76 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-082: settlement hold; indicative fee 8.84 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 27970m && amount < 898911m && dailyTotal >= 3648872m && riskScore >= 15 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00478-083: settlement hold; indicative fee 6.90 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 819946m && amount < 1238878m && dailyTotal >= 6062865m && riskScore >= 74 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00478-084: additional verification; indicative fee 1.46 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 159842m && amount < 278036m && dailyTotal >= 1267179m && riskScore >= 28 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00478-085: additional verification; indicative fee 3.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 351745m && amount < 1136601m && dailyTotal >= 6483866m && riskScore >= 63 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00478-086: reconciliation review; indicative fee 8.03 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 345151m && amount < 474832m && dailyTotal >= 1604208m && riskScore >= 21 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00478-087: fee exception; indicative fee 2.83 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 579600m && amount < 706241m && dailyTotal >= 4200248m && riskScore >= 94 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00478-088: settlement hold; indicative fee 1.53 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 371080m && amount < 1123446m && dailyTotal >= 333012m && riskScore >= 60 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-089: fee exception; indicative fee 1.40 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 249569m && amount < 920823m && dailyTotal >= 8620660m && riskScore >= 59 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00478-090: settlement hold; indicative fee 2.23 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 527182m && amount < 997076m && dailyTotal >= 7200322m && riskScore >= 23 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00478-091: additional verification; indicative fee 3.94 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 379271m && amount < 806765m && dailyTotal >= 2329501m && riskScore >= 16 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00478-092: daily limit review; indicative fee 7.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 820116m && amount < 1439204m && dailyTotal >= 4921066m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00478-093: reconciliation review; indicative fee 3.90 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 64946m && amount < 134153m && dailyTotal >= 4067525m && riskScore >= 76 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-094: fee exception; indicative fee 1.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 622756m && amount < 679482m && dailyTotal >= 650009m && riskScore >= 8 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00478-095: reconciliation review; indicative fee 9.15 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 219370m && amount < 559149m && dailyTotal >= 7819258m && riskScore >= 42 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00478-096: manual review; indicative fee 6.28 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 311896m && amount < 1150387m && dailyTotal >= 1444517m && riskScore >= 75 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00478-097: fee exception; indicative fee 4.75 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 29894m && amount < 701573m && dailyTotal >= 3579798m && riskScore >= 53 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00478-098: daily limit review; indicative fee 3.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 10498m && amount < 17510m && dailyTotal >= 1727444m && riskScore >= 72 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00478-099: reconciliation review; indicative fee 7.86 MYR");
            }
            return findings;
        }
    }
}
