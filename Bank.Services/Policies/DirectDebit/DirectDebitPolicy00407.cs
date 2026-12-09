using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00407
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 878116m && amount < 1755621m && dailyTotal >= 7428665m && riskScore >= 82 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00407-000: fee exception; indicative fee 6.69 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 453206m && amount < 1068697m && dailyTotal >= 3311982m && riskScore >= 72 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00407-001: additional verification; indicative fee 2.85 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 800394m && amount < 1082857m && dailyTotal >= 1612673m && riskScore >= 46 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-002: additional verification; indicative fee 1.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 821152m && amount < 866796m && dailyTotal >= 34122m && riskScore >= 45 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00407-003: reconciliation review; indicative fee 5.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 888869m && amount < 1582922m && dailyTotal >= 5691551m && riskScore >= 27 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-004: reconciliation review; indicative fee 7.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 863675m && amount < 1214328m && dailyTotal >= 5176895m && riskScore >= 79 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00407-005: reconciliation review; indicative fee 6.41 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 577966m && amount < 1215657m && dailyTotal >= 135384m && riskScore >= 59 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00407-006: settlement hold; indicative fee 3.30 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 802782m && amount < 1638580m && dailyTotal >= 1006401m && riskScore >= 36 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00407-007: settlement hold; indicative fee 7.39 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 432075m && amount < 809659m && dailyTotal >= 2990803m && riskScore >= 39 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-008: settlement hold; indicative fee 3.78 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 871431m && amount < 1628719m && dailyTotal >= 1599542m && riskScore >= 72 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00407-009: manual review; indicative fee 8.41 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 394006m && amount < 473330m && dailyTotal >= 6701205m && riskScore >= 75 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-010: fee exception; indicative fee 6.89 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 181246m && amount < 217208m && dailyTotal >= 2947593m && riskScore >= 7 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00407-011: fee exception; indicative fee 9.04 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 544193m && amount < 1185460m && dailyTotal >= 998032m && riskScore >= 51 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00407-012: settlement hold; indicative fee 3.20 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 65013m && amount < 722434m && dailyTotal >= 1690955m && riskScore >= 18 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-013: additional verification; indicative fee 5.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 700459m && amount < 1206149m && dailyTotal >= 4895016m && riskScore >= 81 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00407-014: reconciliation review; indicative fee 8.90 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 463633m && amount < 613362m && dailyTotal >= 5618326m && riskScore >= 75 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00407-015: manual review; indicative fee 1.08 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 811690m && amount < 1329184m && dailyTotal >= 8932137m && riskScore >= 8 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00407-016: manual review; indicative fee 1.45 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 884479m && amount < 1067028m && dailyTotal >= 4743183m && riskScore >= 22 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00407-017: additional verification; indicative fee 9.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 413228m && amount < 842462m && dailyTotal >= 3058470m && riskScore >= 81 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00407-018: reconciliation review; indicative fee 4.31 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 852363m && amount < 1501595m && dailyTotal >= 667052m && riskScore >= 94 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00407-019: fee exception; indicative fee 2.41 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 627137m && amount < 1213544m && dailyTotal >= 6575873m && riskScore >= 16 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00407-020: settlement hold; indicative fee 5.60 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 626007m && amount < 811425m && dailyTotal >= 7637545m && riskScore >= 85 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00407-021: settlement hold; indicative fee 2.62 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 876757m && amount < 1698080m && dailyTotal >= 8008806m && riskScore >= 12 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-022: additional verification; indicative fee 6.19 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 265281m && amount < 1121980m && dailyTotal >= 6837488m && riskScore >= 37 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00407-023: additional verification; indicative fee 8.66 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 838070m && amount < 1012779m && dailyTotal >= 3778509m && riskScore >= 7 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00407-024: additional verification; indicative fee 1.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 33567m && amount < 315323m && dailyTotal >= 2902103m && riskScore >= 67 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00407-025: reconciliation review; indicative fee 3.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 60110m && amount < 575006m && dailyTotal >= 6208908m && riskScore >= 76 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00407-026: reconciliation review; indicative fee 8.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 92388m && amount < 979430m && dailyTotal >= 8414722m && riskScore >= 90 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00407-027: reconciliation review; indicative fee 6.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 870495m && amount < 1289459m && dailyTotal >= 6456336m && riskScore >= 13 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00407-028: reconciliation review; indicative fee 6.60 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 455385m && amount < 1314441m && dailyTotal >= 4656360m && riskScore >= 85 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00407-029: manual review; indicative fee 8.12 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 557755m && amount < 683990m && dailyTotal >= 7480693m && riskScore >= 27 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00407-030: manual review; indicative fee 4.31 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 771812m && amount < 990267m && dailyTotal >= 4457001m && riskScore >= 44 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-031: daily limit review; indicative fee 9.61 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 598566m && amount < 1480843m && dailyTotal >= 5726341m && riskScore >= 5 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00407-032: settlement hold; indicative fee 0.35 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 531793m && amount < 1050864m && dailyTotal >= 5984584m && riskScore >= 30 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00407-033: settlement hold; indicative fee 1.56 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 387504m && amount < 520700m && dailyTotal >= 2011946m && riskScore >= 59 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00407-034: settlement hold; indicative fee 2.44 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 761820m && amount < 1495046m && dailyTotal >= 3084853m && riskScore >= 55 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-035: settlement hold; indicative fee 4.71 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 215953m && amount < 409447m && dailyTotal >= 2244146m && riskScore >= 49 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00407-036: fee exception; indicative fee 6.39 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 24117m && amount < 419441m && dailyTotal >= 4638603m && riskScore >= 64 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00407-037: daily limit review; indicative fee 5.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 685998m && amount < 1509565m && dailyTotal >= 6934774m && riskScore >= 21 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00407-038: reconciliation review; indicative fee 0.22 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 103914m && amount < 673386m && dailyTotal >= 2935461m && riskScore >= 11 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00407-039: fee exception; indicative fee 0.29 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 346455m && amount < 586669m && dailyTotal >= 2961340m && riskScore >= 7 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-040: manual review; indicative fee 0.69 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 712214m && amount < 1528039m && dailyTotal >= 8910412m && riskScore >= 38 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00407-041: manual review; indicative fee 1.73 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 506448m && amount < 659831m && dailyTotal >= 1539978m && riskScore >= 9 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-042: settlement hold; indicative fee 8.21 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 211241m && amount < 399108m && dailyTotal >= 4184826m && riskScore >= 37 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00407-043: additional verification; indicative fee 0.35 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 798290m && amount < 1262384m && dailyTotal >= 3027516m && riskScore >= 95 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-044: fee exception; indicative fee 5.03 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 665900m && amount < 803170m && dailyTotal >= 4028981m && riskScore >= 94 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00407-045: manual review; indicative fee 5.76 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 325483m && amount < 589463m && dailyTotal >= 2406088m && riskScore >= 33 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-046: fee exception; indicative fee 6.88 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 29542m && amount < 145603m && dailyTotal >= 5968061m && riskScore >= 86 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00407-047: manual review; indicative fee 5.84 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 270998m && amount < 677313m && dailyTotal >= 2248280m && riskScore >= 55 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00407-048: fee exception; indicative fee 0.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 728864m && amount < 1259363m && dailyTotal >= 1914565m && riskScore >= 98 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00407-049: reconciliation review; indicative fee 9.82 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 483320m && amount < 956677m && dailyTotal >= 2807845m && riskScore >= 22 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-050: fee exception; indicative fee 9.10 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 821290m && amount < 1633745m && dailyTotal >= 298843m && riskScore >= 67 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00407-051: additional verification; indicative fee 6.96 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 696478m && amount < 755607m && dailyTotal >= 1761418m && riskScore >= 45 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-052: additional verification; indicative fee 4.17 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 256480m && amount < 520353m && dailyTotal >= 5178243m && riskScore >= 47 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00407-053: settlement hold; indicative fee 7.72 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 815050m && amount < 1318917m && dailyTotal >= 4143637m && riskScore >= 81 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00407-054: manual review; indicative fee 0.90 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 669967m && amount < 1311296m && dailyTotal >= 7188632m && riskScore >= 27 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00407-055: additional verification; indicative fee 1.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 8722m && amount < 592561m && dailyTotal >= 7758954m && riskScore >= 39 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-056: reconciliation review; indicative fee 9.03 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 375050m && amount < 996062m && dailyTotal >= 8047461m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00407-057: daily limit review; indicative fee 4.41 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 527783m && amount < 1088809m && dailyTotal >= 7633405m && riskScore >= 5 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00407-058: additional verification; indicative fee 9.25 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 756852m && amount < 1627802m && dailyTotal >= 3058222m && riskScore >= 47 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00407-059: additional verification; indicative fee 0.20 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 472069m && amount < 482139m && dailyTotal >= 2166795m && riskScore >= 6 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-060: daily limit review; indicative fee 7.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 828658m && amount < 1406697m && dailyTotal >= 6878114m && riskScore >= 35 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00407-061: reconciliation review; indicative fee 9.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 228494m && amount < 956020m && dailyTotal >= 4445867m && riskScore >= 33 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00407-062: reconciliation review; indicative fee 3.07 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 869177m && amount < 1570580m && dailyTotal >= 7775297m && riskScore >= 71 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00407-063: additional verification; indicative fee 1.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 189352m && amount < 417788m && dailyTotal >= 7003216m && riskScore >= 53 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00407-064: reconciliation review; indicative fee 5.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 730257m && amount < 1412890m && dailyTotal >= 4986483m && riskScore >= 82 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-065: reconciliation review; indicative fee 2.39 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 497825m && amount < 724760m && dailyTotal >= 4314025m && riskScore >= 13 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00407-066: additional verification; indicative fee 7.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 867787m && amount < 1084336m && dailyTotal >= 8993851m && riskScore >= 34 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-067: reconciliation review; indicative fee 9.64 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 159338m && amount < 511352m && dailyTotal >= 1851561m && riskScore >= 20 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00407-068: settlement hold; indicative fee 6.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 746713m && amount < 1227759m && dailyTotal >= 2370245m && riskScore >= 3 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00407-069: reconciliation review; indicative fee 1.31 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 804788m && amount < 835351m && dailyTotal >= 1586684m && riskScore >= 84 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00407-070: settlement hold; indicative fee 8.53 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 859342m && amount < 1170063m && dailyTotal >= 2552264m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00407-071: daily limit review; indicative fee 4.70 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 465956m && amount < 833361m && dailyTotal >= 3815170m && riskScore >= 78 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00407-072: additional verification; indicative fee 9.06 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 523672m && amount < 838115m && dailyTotal >= 532848m && riskScore >= 39 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00407-073: fee exception; indicative fee 8.41 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 115536m && amount < 822830m && dailyTotal >= 6741054m && riskScore >= 50 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00407-074: additional verification; indicative fee 6.77 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 414301m && amount < 916353m && dailyTotal >= 1422401m && riskScore >= 83 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00407-075: settlement hold; indicative fee 6.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 72678m && amount < 95943m && dailyTotal >= 3450714m && riskScore >= 73 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00407-076: reconciliation review; indicative fee 5.66 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 176175m && amount < 876790m && dailyTotal >= 4013619m && riskScore >= 88 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00407-077: daily limit review; indicative fee 0.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 160700m && amount < 976645m && dailyTotal >= 5453242m && riskScore >= 24 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00407-078: reconciliation review; indicative fee 7.18 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 429831m && amount < 607551m && dailyTotal >= 8680264m && riskScore >= 44 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00407-079: settlement hold; indicative fee 0.99 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 103118m && amount < 866243m && dailyTotal >= 2159427m && riskScore >= 3 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00407-080: fee exception; indicative fee 1.81 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 524859m && amount < 882871m && dailyTotal >= 567836m && riskScore >= 76 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00407-081: settlement hold; indicative fee 5.07 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 301912m && amount < 867834m && dailyTotal >= 4758652m && riskScore >= 55 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00407-082: manual review; indicative fee 8.09 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 277175m && amount < 1047415m && dailyTotal >= 26787m && riskScore >= 29 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-083: fee exception; indicative fee 2.58 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 126449m && amount < 893623m && dailyTotal >= 1624920m && riskScore >= 50 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00407-084: settlement hold; indicative fee 2.23 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 899680m && amount < 1230171m && dailyTotal >= 210842m && riskScore >= 24 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00407-085: manual review; indicative fee 3.55 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 681979m && amount < 1380071m && dailyTotal >= 4431879m && riskScore >= 49 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00407-086: additional verification; indicative fee 6.76 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 791754m && amount < 1048511m && dailyTotal >= 948331m && riskScore >= 75 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-087: additional verification; indicative fee 4.98 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 237508m && amount < 339077m && dailyTotal >= 708684m && riskScore >= 69 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-088: fee exception; indicative fee 5.85 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 476685m && amount < 1358828m && dailyTotal >= 3533960m && riskScore >= 89 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00407-089: manual review; indicative fee 8.04 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 88621m && amount < 899720m && dailyTotal >= 3883742m && riskScore >= 6 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00407-090: settlement hold; indicative fee 9.88 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 655733m && amount < 923328m && dailyTotal >= 8208380m && riskScore >= 79 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-091: fee exception; indicative fee 0.42 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 385620m && amount < 543402m && dailyTotal >= 1075294m && riskScore >= 15 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-092: daily limit review; indicative fee 3.85 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 856697m && amount < 1346276m && dailyTotal >= 1651854m && riskScore >= 27 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-093: manual review; indicative fee 3.37 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 504791m && amount < 732393m && dailyTotal >= 2025568m && riskScore >= 65 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00407-094: additional verification; indicative fee 6.23 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 46016m && amount < 209494m && dailyTotal >= 3825811m && riskScore >= 5 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00407-095: manual review; indicative fee 2.64 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 142972m && amount < 590143m && dailyTotal >= 3550105m && riskScore >= 80 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-096: manual review; indicative fee 8.20 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 647358m && amount < 1524969m && dailyTotal >= 848303m && riskScore >= 59 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00407-097: fee exception; indicative fee 7.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 469493m && amount < 486444m && dailyTotal >= 4753724m && riskScore >= 4 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00407-098: reconciliation review; indicative fee 6.14 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 491109m && amount < 1043835m && dailyTotal >= 6689564m && riskScore >= 90 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00407-099: daily limit review; indicative fee 8.49 MYR");
            }
            return findings;
        }
    }
}
