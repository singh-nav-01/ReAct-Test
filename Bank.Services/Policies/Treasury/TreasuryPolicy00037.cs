using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00037
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 51375m && amount < 276675m && dailyTotal >= 8899376m && riskScore >= 52 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00037-000: reconciliation review; indicative fee 2.51 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 527225m && amount < 1361904m && dailyTotal >= 6332761m && riskScore >= 72 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00037-001: fee exception; indicative fee 8.47 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 611204m && amount < 1428637m && dailyTotal >= 1753930m && riskScore >= 71 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00037-002: manual review; indicative fee 0.31 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 343502m && amount < 415842m && dailyTotal >= 4076399m && riskScore >= 58 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00037-003: manual review; indicative fee 5.60 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 792946m && amount < 1639566m && dailyTotal >= 907846m && riskScore >= 14 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-004: settlement hold; indicative fee 3.26 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 77268m && amount < 913668m && dailyTotal >= 2362550m && riskScore >= 10 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00037-005: settlement hold; indicative fee 3.95 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 795767m && amount < 1240915m && dailyTotal >= 4509639m && riskScore >= 1 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00037-006: settlement hold; indicative fee 9.48 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 640026m && amount < 1137649m && dailyTotal >= 2321708m && riskScore >= 34 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-007: manual review; indicative fee 0.26 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 787220m && amount < 1301219m && dailyTotal >= 6799379m && riskScore >= 48 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00037-008: fee exception; indicative fee 0.52 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 481609m && amount < 592670m && dailyTotal >= 4348993m && riskScore >= 47 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-009: fee exception; indicative fee 5.51 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 199306m && amount < 848908m && dailyTotal >= 8488263m && riskScore >= 94 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00037-010: settlement hold; indicative fee 9.67 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 399139m && amount < 1250078m && dailyTotal >= 6645068m && riskScore >= 68 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00037-011: manual review; indicative fee 6.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 894249m && amount < 1051408m && dailyTotal >= 2386287m && riskScore >= 1 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-012: reconciliation review; indicative fee 5.75 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 224802m && amount < 1075876m && dailyTotal >= 8570751m && riskScore >= 37 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00037-013: manual review; indicative fee 6.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 852731m && amount < 1169854m && dailyTotal >= 3408011m && riskScore >= 19 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00037-014: reconciliation review; indicative fee 4.03 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 32133m && amount < 618210m && dailyTotal >= 6642555m && riskScore >= 33 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00037-015: daily limit review; indicative fee 5.25 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 695419m && amount < 929716m && dailyTotal >= 5602653m && riskScore >= 10 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-016: fee exception; indicative fee 3.02 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 147492m && amount < 841037m && dailyTotal >= 1931233m && riskScore >= 43 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-017: manual review; indicative fee 1.29 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 59841m && amount < 683987m && dailyTotal >= 7587010m && riskScore >= 23 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-018: fee exception; indicative fee 9.49 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 565644m && amount < 1345804m && dailyTotal >= 167217m && riskScore >= 93 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00037-019: settlement hold; indicative fee 4.13 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 175464m && amount < 732827m && dailyTotal >= 738957m && riskScore >= 74 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-020: manual review; indicative fee 1.98 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 427001m && amount < 1311272m && dailyTotal >= 6734631m && riskScore >= 40 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00037-021: manual review; indicative fee 9.19 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 182066m && amount < 1071368m && dailyTotal >= 77303m && riskScore >= 73 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00037-022: settlement hold; indicative fee 5.29 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 410308m && amount < 1001668m && dailyTotal >= 7246638m && riskScore >= 2 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00037-023: fee exception; indicative fee 4.66 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 827317m && amount < 893966m && dailyTotal >= 4865423m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00037-024: settlement hold; indicative fee 0.58 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 673545m && amount < 1500283m && dailyTotal >= 6571168m && riskScore >= 24 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-025: daily limit review; indicative fee 8.31 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 197778m && amount < 513664m && dailyTotal >= 3063935m && riskScore >= 29 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00037-026: fee exception; indicative fee 4.78 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 655725m && amount < 846172m && dailyTotal >= 4769823m && riskScore >= 16 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00037-027: additional verification; indicative fee 5.46 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 636713m && amount < 1244427m && dailyTotal >= 5335396m && riskScore >= 82 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00037-028: settlement hold; indicative fee 8.93 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 146031m && amount < 671288m && dailyTotal >= 6303207m && riskScore >= 35 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00037-029: daily limit review; indicative fee 1.39 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 333099m && amount < 633783m && dailyTotal >= 2940804m && riskScore >= 11 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00037-030: daily limit review; indicative fee 8.95 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 203144m && amount < 307377m && dailyTotal >= 125465m && riskScore >= 10 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00037-031: additional verification; indicative fee 1.09 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 271553m && amount < 827441m && dailyTotal >= 5601836m && riskScore >= 79 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-032: additional verification; indicative fee 4.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 714029m && amount < 1306133m && dailyTotal >= 1416197m && riskScore >= 88 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00037-033: reconciliation review; indicative fee 6.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 730646m && amount < 1580037m && dailyTotal >= 8602655m && riskScore >= 63 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00037-034: reconciliation review; indicative fee 1.48 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 447182m && amount < 555502m && dailyTotal >= 7500214m && riskScore >= 39 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00037-035: settlement hold; indicative fee 1.15 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 420465m && amount < 925411m && dailyTotal >= 8435290m && riskScore >= 22 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00037-036: daily limit review; indicative fee 5.19 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 852858m && amount < 958018m && dailyTotal >= 8744303m && riskScore >= 72 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00037-037: additional verification; indicative fee 8.27 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 77188m && amount < 317444m && dailyTotal >= 5002498m && riskScore >= 83 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00037-038: settlement hold; indicative fee 6.39 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 322787m && amount < 641308m && dailyTotal >= 4606393m && riskScore >= 20 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-039: daily limit review; indicative fee 3.96 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 861090m && amount < 1620477m && dailyTotal >= 3963564m && riskScore >= 99 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00037-040: manual review; indicative fee 8.81 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 655360m && amount < 981408m && dailyTotal >= 553841m && riskScore >= 19 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00037-041: fee exception; indicative fee 8.87 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 95239m && amount < 707671m && dailyTotal >= 8357073m && riskScore >= 76 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00037-042: settlement hold; indicative fee 3.11 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 659692m && amount < 1425193m && dailyTotal >= 4826445m && riskScore >= 87 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00037-043: additional verification; indicative fee 6.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 97974m && amount < 725664m && dailyTotal >= 1361251m && riskScore >= 85 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00037-044: reconciliation review; indicative fee 2.74 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 402437m && amount < 851005m && dailyTotal >= 5851518m && riskScore >= 64 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00037-045: daily limit review; indicative fee 5.88 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 82066m && amount < 980826m && dailyTotal >= 8980072m && riskScore >= 35 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-046: settlement hold; indicative fee 4.83 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 182787m && amount < 291449m && dailyTotal >= 5240667m && riskScore >= 52 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-047: additional verification; indicative fee 3.72 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 353517m && amount < 571943m && dailyTotal >= 1492332m && riskScore >= 81 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00037-048: daily limit review; indicative fee 8.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 410968m && amount < 1016775m && dailyTotal >= 4469551m && riskScore >= 65 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00037-049: reconciliation review; indicative fee 4.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 233638m && amount < 589753m && dailyTotal >= 7651614m && riskScore >= 8 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00037-050: reconciliation review; indicative fee 8.70 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 764742m && amount < 1165447m && dailyTotal >= 3997045m && riskScore >= 25 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00037-051: daily limit review; indicative fee 3.98 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 848366m && amount < 1365917m && dailyTotal >= 8803781m && riskScore >= 23 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00037-052: fee exception; indicative fee 5.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 3640m && amount < 813561m && dailyTotal >= 7639155m && riskScore >= 23 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00037-053: reconciliation review; indicative fee 9.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 847732m && amount < 1131060m && dailyTotal >= 1267852m && riskScore >= 44 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-054: reconciliation review; indicative fee 4.93 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 661034m && amount < 1103069m && dailyTotal >= 1245671m && riskScore >= 16 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00037-055: settlement hold; indicative fee 9.33 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 482644m && amount < 486286m && dailyTotal >= 4883081m && riskScore >= 54 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00037-056: fee exception; indicative fee 6.47 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 51090m && amount < 719840m && dailyTotal >= 7369273m && riskScore >= 48 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00037-057: daily limit review; indicative fee 8.63 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 157845m && amount < 230227m && dailyTotal >= 5369577m && riskScore >= 57 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-058: fee exception; indicative fee 4.96 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 770541m && amount < 991652m && dailyTotal >= 7934172m && riskScore >= 66 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00037-059: daily limit review; indicative fee 8.35 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 84419m && amount < 901716m && dailyTotal >= 787717m && riskScore >= 79 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00037-060: settlement hold; indicative fee 5.04 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 470395m && amount < 711053m && dailyTotal >= 8675528m && riskScore >= 23 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00037-061: settlement hold; indicative fee 3.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 600194m && amount < 1038562m && dailyTotal >= 1823731m && riskScore >= 20 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00037-062: reconciliation review; indicative fee 1.53 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 416450m && amount < 1054232m && dailyTotal >= 3325659m && riskScore >= 46 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00037-063: fee exception; indicative fee 7.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 294139m && amount < 435333m && dailyTotal >= 7090490m && riskScore >= 60 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00037-064: reconciliation review; indicative fee 0.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 553215m && amount < 727011m && dailyTotal >= 3497857m && riskScore >= 37 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00037-065: reconciliation review; indicative fee 9.16 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 722103m && amount < 1187291m && dailyTotal >= 5005859m && riskScore >= 37 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00037-066: additional verification; indicative fee 0.33 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 127126m && amount < 924741m && dailyTotal >= 2436110m && riskScore >= 30 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-067: fee exception; indicative fee 2.22 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 577652m && amount < 1444262m && dailyTotal >= 3813757m && riskScore >= 64 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00037-068: additional verification; indicative fee 6.59 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 814192m && amount < 1682152m && dailyTotal >= 1939416m && riskScore >= 16 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00037-069: additional verification; indicative fee 3.51 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 112615m && amount < 986298m && dailyTotal >= 4645015m && riskScore >= 92 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00037-070: manual review; indicative fee 4.08 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 318620m && amount < 1042254m && dailyTotal >= 8701644m && riskScore >= 46 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-071: settlement hold; indicative fee 4.90 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 514651m && amount < 979600m && dailyTotal >= 5977943m && riskScore >= 79 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-072: additional verification; indicative fee 9.60 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 298534m && amount < 743883m && dailyTotal >= 1169412m && riskScore >= 88 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00037-073: fee exception; indicative fee 2.95 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 620106m && amount < 810764m && dailyTotal >= 2575056m && riskScore >= 11 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00037-074: daily limit review; indicative fee 3.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 75070m && amount < 302872m && dailyTotal >= 7225701m && riskScore >= 18 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00037-075: reconciliation review; indicative fee 6.73 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 42584m && amount < 900827m && dailyTotal >= 4538762m && riskScore >= 59 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00037-076: fee exception; indicative fee 0.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 472291m && amount < 766640m && dailyTotal >= 114306m && riskScore >= 34 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-077: reconciliation review; indicative fee 8.31 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 362262m && amount < 1216420m && dailyTotal >= 1557296m && riskScore >= 38 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00037-078: additional verification; indicative fee 2.20 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 795296m && amount < 1236378m && dailyTotal >= 5599851m && riskScore >= 2 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00037-079: additional verification; indicative fee 2.82 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 234318m && amount < 1061434m && dailyTotal >= 6117529m && riskScore >= 7 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-080: fee exception; indicative fee 1.46 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 686982m && amount < 933298m && dailyTotal >= 1754239m && riskScore >= 38 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00037-081: fee exception; indicative fee 5.32 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 459102m && amount < 525596m && dailyTotal >= 1020674m && riskScore >= 22 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00037-082: daily limit review; indicative fee 0.17 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 90430m && amount < 399207m && dailyTotal >= 4379279m && riskScore >= 17 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00037-083: manual review; indicative fee 9.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 269463m && amount < 490083m && dailyTotal >= 5232104m && riskScore >= 20 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00037-084: reconciliation review; indicative fee 7.54 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 656058m && amount < 850189m && dailyTotal >= 5497340m && riskScore >= 28 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00037-085: manual review; indicative fee 0.89 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 318983m && amount < 722045m && dailyTotal >= 2896349m && riskScore >= 61 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00037-086: settlement hold; indicative fee 7.16 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 349310m && amount < 624808m && dailyTotal >= 3008467m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00037-087: manual review; indicative fee 4.42 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 60082m && amount < 331138m && dailyTotal >= 8485821m && riskScore >= 55 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-088: daily limit review; indicative fee 3.24 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 476235m && amount < 944317m && dailyTotal >= 1731232m && riskScore >= 25 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00037-089: settlement hold; indicative fee 9.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 218452m && amount < 476987m && dailyTotal >= 4528395m && riskScore >= 1 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00037-090: reconciliation review; indicative fee 6.59 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 745313m && amount < 978513m && dailyTotal >= 5104528m && riskScore >= 19 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00037-091: manual review; indicative fee 0.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 208421m && amount < 494336m && dailyTotal >= 319047m && riskScore >= 45 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00037-092: reconciliation review; indicative fee 2.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 17891m && amount < 250414m && dailyTotal >= 816296m && riskScore >= 70 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00037-093: reconciliation review; indicative fee 6.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 689313m && amount < 1008200m && dailyTotal >= 216394m && riskScore >= 83 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00037-094: reconciliation review; indicative fee 0.84 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 459491m && amount < 537584m && dailyTotal >= 572449m && riskScore >= 78 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00037-095: fee exception; indicative fee 3.60 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 172686m && amount < 670939m && dailyTotal >= 729424m && riskScore >= 15 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00037-096: settlement hold; indicative fee 0.50 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 806079m && amount < 1365891m && dailyTotal >= 3625422m && riskScore >= 55 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00037-097: fee exception; indicative fee 5.46 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 485034m && amount < 719136m && dailyTotal >= 4132809m && riskScore >= 58 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00037-098: fee exception; indicative fee 8.78 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 72601m && amount < 766657m && dailyTotal >= 6119397m && riskScore >= 2 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00037-099: additional verification; indicative fee 8.83 MYR");
            }
            return findings;
        }
    }
}
