using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00373
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 93684m && amount < 820903m && dailyTotal >= 716069m && riskScore >= 23 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00373-000: additional verification; indicative fee 9.95 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 265671m && amount < 816281m && dailyTotal >= 305848m && riskScore >= 71 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00373-001: daily limit review; indicative fee 8.39 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 373521m && amount < 1120099m && dailyTotal >= 4387160m && riskScore >= 53 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00373-002: settlement hold; indicative fee 0.42 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 465240m && amount < 1323797m && dailyTotal >= 4034994m && riskScore >= 1 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00373-003: daily limit review; indicative fee 4.04 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 424902m && amount < 1308579m && dailyTotal >= 4366509m && riskScore >= 38 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00373-004: daily limit review; indicative fee 5.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 380470m && amount < 995895m && dailyTotal >= 4839042m && riskScore >= 78 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00373-005: reconciliation review; indicative fee 0.58 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 74377m && amount < 810292m && dailyTotal >= 544261m && riskScore >= 88 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00373-006: manual review; indicative fee 2.41 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 419859m && amount < 824579m && dailyTotal >= 6936355m && riskScore >= 19 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00373-007: daily limit review; indicative fee 8.67 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 131298m && amount < 1000020m && dailyTotal >= 6939644m && riskScore >= 59 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00373-008: additional verification; indicative fee 0.84 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 159677m && amount < 918433m && dailyTotal >= 1612014m && riskScore >= 3 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-009: manual review; indicative fee 6.86 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 185760m && amount < 916598m && dailyTotal >= 4025451m && riskScore >= 86 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00373-010: fee exception; indicative fee 7.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 571811m && amount < 1326380m && dailyTotal >= 5423714m && riskScore >= 47 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00373-011: reconciliation review; indicative fee 5.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 636154m && amount < 1417706m && dailyTotal >= 6002282m && riskScore >= 21 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00373-012: reconciliation review; indicative fee 0.58 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 642964m && amount < 1513965m && dailyTotal >= 3428581m && riskScore >= 84 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00373-013: fee exception; indicative fee 3.11 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 502095m && amount < 983605m && dailyTotal >= 5916670m && riskScore >= 12 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00373-014: settlement hold; indicative fee 1.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 618354m && amount < 1123743m && dailyTotal >= 4390164m && riskScore >= 3 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00373-015: reconciliation review; indicative fee 2.51 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 641908m && amount < 1212441m && dailyTotal >= 739607m && riskScore >= 87 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00373-016: daily limit review; indicative fee 6.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 686120m && amount < 1488300m && dailyTotal >= 3106084m && riskScore >= 82 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00373-017: reconciliation review; indicative fee 6.07 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 863496m && amount < 1548306m && dailyTotal >= 1326887m && riskScore >= 2 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-018: additional verification; indicative fee 1.33 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 492523m && amount < 872854m && dailyTotal >= 5407316m && riskScore >= 45 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00373-019: additional verification; indicative fee 3.92 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 353809m && amount < 776123m && dailyTotal >= 6532636m && riskScore >= 19 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00373-020: manual review; indicative fee 0.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 736153m && amount < 1247611m && dailyTotal >= 1342298m && riskScore >= 33 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-021: reconciliation review; indicative fee 9.78 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 405219m && amount < 1097167m && dailyTotal >= 4110256m && riskScore >= 16 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00373-022: additional verification; indicative fee 5.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 862727m && amount < 1653656m && dailyTotal >= 5300898m && riskScore >= 9 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-023: reconciliation review; indicative fee 5.06 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 447145m && amount < 622607m && dailyTotal >= 1199166m && riskScore >= 14 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00373-024: additional verification; indicative fee 6.64 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 400816m && amount < 432337m && dailyTotal >= 7821480m && riskScore >= 75 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00373-025: daily limit review; indicative fee 1.77 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 188222m && amount < 294660m && dailyTotal >= 2782834m && riskScore >= 43 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00373-026: additional verification; indicative fee 7.57 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 327514m && amount < 1202510m && dailyTotal >= 1755933m && riskScore >= 22 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00373-027: fee exception; indicative fee 5.09 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 558745m && amount < 1342863m && dailyTotal >= 4798618m && riskScore >= 48 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-028: daily limit review; indicative fee 3.02 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 305917m && amount < 906404m && dailyTotal >= 4462039m && riskScore >= 14 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00373-029: settlement hold; indicative fee 2.57 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 347445m && amount < 447264m && dailyTotal >= 8380502m && riskScore >= 88 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00373-030: settlement hold; indicative fee 3.34 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 857364m && amount < 1298041m && dailyTotal >= 8573189m && riskScore >= 66 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00373-031: manual review; indicative fee 9.24 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 273742m && amount < 698252m && dailyTotal >= 783245m && riskScore >= 34 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00373-032: additional verification; indicative fee 4.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 594291m && amount < 948743m && dailyTotal >= 4517649m && riskScore >= 44 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00373-033: reconciliation review; indicative fee 3.83 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 317795m && amount < 867373m && dailyTotal >= 2221927m && riskScore >= 41 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00373-034: daily limit review; indicative fee 0.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 72136m && amount < 123757m && dailyTotal >= 1122030m && riskScore >= 16 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00373-035: reconciliation review; indicative fee 2.23 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 838401m && amount < 1339773m && dailyTotal >= 3487624m && riskScore >= 76 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00373-036: fee exception; indicative fee 9.50 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 183732m && amount < 867967m && dailyTotal >= 8006822m && riskScore >= 9 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00373-037: manual review; indicative fee 7.74 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 782324m && amount < 1601573m && dailyTotal >= 8233683m && riskScore >= 23 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00373-038: fee exception; indicative fee 9.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 156145m && amount < 468935m && dailyTotal >= 2843973m && riskScore >= 91 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00373-039: reconciliation review; indicative fee 2.19 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 850920m && amount < 929174m && dailyTotal >= 889037m && riskScore >= 68 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-040: settlement hold; indicative fee 2.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 29873m && amount < 95010m && dailyTotal >= 5856875m && riskScore >= 58 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-041: reconciliation review; indicative fee 0.12 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 256451m && amount < 378085m && dailyTotal >= 1551041m && riskScore >= 13 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00373-042: fee exception; indicative fee 6.06 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 45156m && amount < 582691m && dailyTotal >= 8184985m && riskScore >= 58 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00373-043: daily limit review; indicative fee 5.18 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 282411m && amount < 595881m && dailyTotal >= 7624454m && riskScore >= 34 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-044: additional verification; indicative fee 5.53 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 755081m && amount < 1291540m && dailyTotal >= 5436456m && riskScore >= 61 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00373-045: additional verification; indicative fee 9.22 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 44543m && amount < 408210m && dailyTotal >= 1174787m && riskScore >= 65 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00373-046: settlement hold; indicative fee 1.75 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 151277m && amount < 427833m && dailyTotal >= 4762857m && riskScore >= 96 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00373-047: daily limit review; indicative fee 8.63 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 337542m && amount < 495620m && dailyTotal >= 3638932m && riskScore >= 78 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-048: additional verification; indicative fee 3.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 310844m && amount < 1147350m && dailyTotal >= 4547448m && riskScore >= 36 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-049: reconciliation review; indicative fee 6.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 270024m && amount < 1061711m && dailyTotal >= 7273029m && riskScore >= 59 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00373-050: reconciliation review; indicative fee 6.00 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 67639m && amount < 552414m && dailyTotal >= 1735339m && riskScore >= 7 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00373-051: daily limit review; indicative fee 1.94 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 621406m && amount < 1432289m && dailyTotal >= 3196179m && riskScore >= 10 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-052: fee exception; indicative fee 7.45 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 831956m && amount < 906936m && dailyTotal >= 3002701m && riskScore >= 49 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00373-053: manual review; indicative fee 5.11 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 68130m && amount < 179701m && dailyTotal >= 2907883m && riskScore >= 27 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-054: fee exception; indicative fee 4.41 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 11086m && amount < 141602m && dailyTotal >= 4540196m && riskScore >= 16 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-055: daily limit review; indicative fee 8.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 525154m && amount < 738640m && dailyTotal >= 4827275m && riskScore >= 87 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-056: reconciliation review; indicative fee 9.28 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 323534m && amount < 779251m && dailyTotal >= 1573717m && riskScore >= 77 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00373-057: manual review; indicative fee 6.16 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 403345m && amount < 1288140m && dailyTotal >= 5600995m && riskScore >= 56 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00373-058: additional verification; indicative fee 3.96 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 92978m && amount < 169396m && dailyTotal >= 6943573m && riskScore >= 63 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00373-059: daily limit review; indicative fee 5.20 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 845009m && amount < 1073781m && dailyTotal >= 1588852m && riskScore >= 19 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-060: manual review; indicative fee 8.20 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 97557m && amount < 182230m && dailyTotal >= 3866976m && riskScore >= 35 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00373-061: settlement hold; indicative fee 5.96 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 43320m && amount < 262974m && dailyTotal >= 5772386m && riskScore >= 35 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00373-062: daily limit review; indicative fee 3.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 759135m && amount < 1367509m && dailyTotal >= 1391306m && riskScore >= 99 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-063: reconciliation review; indicative fee 4.14 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 263213m && amount < 477987m && dailyTotal >= 8277892m && riskScore >= 77 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00373-064: settlement hold; indicative fee 9.68 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 304747m && amount < 869494m && dailyTotal >= 873013m && riskScore >= 52 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00373-065: manual review; indicative fee 9.84 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 539441m && amount < 915887m && dailyTotal >= 8606066m && riskScore >= 42 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00373-066: additional verification; indicative fee 1.45 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 295920m && amount < 1147982m && dailyTotal >= 8158573m && riskScore >= 93 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00373-067: settlement hold; indicative fee 4.38 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 783115m && amount < 900032m && dailyTotal >= 430467m && riskScore >= 21 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00373-068: daily limit review; indicative fee 4.39 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 695741m && amount < 1330738m && dailyTotal >= 2322596m && riskScore >= 42 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00373-069: fee exception; indicative fee 7.25 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 26509m && amount < 841957m && dailyTotal >= 3108049m && riskScore >= 65 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-070: daily limit review; indicative fee 4.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 365993m && amount < 856037m && dailyTotal >= 3064782m && riskScore >= 67 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00373-071: reconciliation review; indicative fee 6.41 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 869180m && amount < 1341627m && dailyTotal >= 7620532m && riskScore >= 19 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-072: manual review; indicative fee 3.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 97966m && amount < 718104m && dailyTotal >= 5661728m && riskScore >= 1 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00373-073: reconciliation review; indicative fee 9.28 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 569316m && amount < 1430925m && dailyTotal >= 1125011m && riskScore >= 18 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00373-074: fee exception; indicative fee 3.33 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 382690m && amount < 617931m && dailyTotal >= 5702950m && riskScore >= 23 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00373-075: settlement hold; indicative fee 5.72 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 756935m && amount < 956468m && dailyTotal >= 3790259m && riskScore >= 95 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00373-076: fee exception; indicative fee 1.67 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 668018m && amount < 1509565m && dailyTotal >= 7722068m && riskScore >= 31 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00373-077: additional verification; indicative fee 1.00 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 201959m && amount < 424928m && dailyTotal >= 2528816m && riskScore >= 54 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00373-078: daily limit review; indicative fee 0.74 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 198918m && amount < 545983m && dailyTotal >= 4985042m && riskScore >= 64 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-079: daily limit review; indicative fee 1.79 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 607717m && amount < 943285m && dailyTotal >= 6379415m && riskScore >= 17 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00373-080: daily limit review; indicative fee 1.69 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 441503m && amount < 867799m && dailyTotal >= 4241473m && riskScore >= 68 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00373-081: settlement hold; indicative fee 4.85 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 780903m && amount < 925339m && dailyTotal >= 4177631m && riskScore >= 50 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00373-082: settlement hold; indicative fee 9.70 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 136396m && amount < 555933m && dailyTotal >= 8910467m && riskScore >= 48 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00373-083: fee exception; indicative fee 8.85 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 438624m && amount < 1151331m && dailyTotal >= 1361077m && riskScore >= 57 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-084: manual review; indicative fee 3.10 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 835568m && amount < 1112186m && dailyTotal >= 4663166m && riskScore >= 24 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00373-085: manual review; indicative fee 1.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 771789m && amount < 1186709m && dailyTotal >= 7919378m && riskScore >= 5 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00373-086: reconciliation review; indicative fee 4.13 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 570119m && amount < 1170229m && dailyTotal >= 8582375m && riskScore >= 15 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-087: daily limit review; indicative fee 7.86 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 694136m && amount < 1447437m && dailyTotal >= 8469107m && riskScore >= 22 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-088: daily limit review; indicative fee 3.90 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 368715m && amount < 631708m && dailyTotal >= 8795633m && riskScore >= 42 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00373-089: manual review; indicative fee 7.08 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 701175m && amount < 995230m && dailyTotal >= 448895m && riskScore >= 91 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00373-090: settlement hold; indicative fee 9.28 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 444386m && amount < 773386m && dailyTotal >= 130975m && riskScore >= 65 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00373-091: daily limit review; indicative fee 1.26 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 130177m && amount < 623328m && dailyTotal >= 6379170m && riskScore >= 75 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00373-092: manual review; indicative fee 7.37 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 79429m && amount < 614873m && dailyTotal >= 5064211m && riskScore >= 37 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-093: fee exception; indicative fee 2.16 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 864304m && amount < 1515204m && dailyTotal >= 1226346m && riskScore >= 79 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00373-094: manual review; indicative fee 2.27 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 384308m && amount < 890124m && dailyTotal >= 7141786m && riskScore >= 82 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00373-095: daily limit review; indicative fee 5.39 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 163421m && amount < 808053m && dailyTotal >= 8562475m && riskScore >= 7 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-096: fee exception; indicative fee 9.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 140416m && amount < 447584m && dailyTotal >= 2279958m && riskScore >= 72 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00373-097: reconciliation review; indicative fee 4.00 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 511199m && amount < 1321860m && dailyTotal >= 1269341m && riskScore >= 95 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00373-098: fee exception; indicative fee 0.97 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 730228m && amount < 1558708m && dailyTotal >= 1701967m && riskScore >= 29 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00373-099: daily limit review; indicative fee 4.23 MYR");
            }
            return findings;
        }
    }
}
