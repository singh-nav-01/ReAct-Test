using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00761
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 210570m && amount < 268300m && dailyTotal >= 7268457m && riskScore >= 92 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00761-000: manual review; indicative fee 8.60 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 515951m && amount < 923994m && dailyTotal >= 4163344m && riskScore >= 56 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00761-001: manual review; indicative fee 8.70 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 829784m && amount < 1334920m && dailyTotal >= 6306782m && riskScore >= 81 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00761-002: fee exception; indicative fee 5.96 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 627415m && amount < 823968m && dailyTotal >= 1792356m && riskScore >= 91 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-003: daily limit review; indicative fee 9.06 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 2662m && amount < 196814m && dailyTotal >= 2773132m && riskScore >= 31 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00761-004: settlement hold; indicative fee 8.36 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 559151m && amount < 680058m && dailyTotal >= 6300536m && riskScore >= 74 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-005: additional verification; indicative fee 0.24 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 334262m && amount < 542373m && dailyTotal >= 208933m && riskScore >= 70 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00761-006: manual review; indicative fee 3.39 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 666129m && amount < 988114m && dailyTotal >= 7365037m && riskScore >= 86 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00761-007: manual review; indicative fee 9.98 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 760249m && amount < 1386273m && dailyTotal >= 6824198m && riskScore >= 84 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00761-008: fee exception; indicative fee 1.38 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 262322m && amount < 771623m && dailyTotal >= 4590909m && riskScore >= 6 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-009: settlement hold; indicative fee 3.38 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 481594m && amount < 1288666m && dailyTotal >= 2672204m && riskScore >= 34 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-010: fee exception; indicative fee 2.49 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 168505m && amount < 599614m && dailyTotal >= 6262926m && riskScore >= 52 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00761-011: manual review; indicative fee 9.27 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 127177m && amount < 806183m && dailyTotal >= 1241565m && riskScore >= 20 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00761-012: fee exception; indicative fee 9.86 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 511034m && amount < 1014139m && dailyTotal >= 2864100m && riskScore >= 68 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-013: manual review; indicative fee 6.32 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 92408m && amount < 335024m && dailyTotal >= 4411744m && riskScore >= 20 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00761-014: manual review; indicative fee 8.23 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 108951m && amount < 892071m && dailyTotal >= 6695585m && riskScore >= 88 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-015: additional verification; indicative fee 6.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 769566m && amount < 802020m && dailyTotal >= 3816856m && riskScore >= 84 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-016: reconciliation review; indicative fee 5.82 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 165961m && amount < 699364m && dailyTotal >= 3342705m && riskScore >= 32 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-017: fee exception; indicative fee 5.10 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 608211m && amount < 1349217m && dailyTotal >= 3834549m && riskScore >= 34 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00761-018: settlement hold; indicative fee 3.21 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 357050m && amount < 1110515m && dailyTotal >= 6204889m && riskScore >= 37 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00761-019: additional verification; indicative fee 6.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 641192m && amount < 1249018m && dailyTotal >= 136463m && riskScore >= 7 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00761-020: reconciliation review; indicative fee 5.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 217557m && amount < 686939m && dailyTotal >= 4494865m && riskScore >= 26 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-021: reconciliation review; indicative fee 5.42 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 114654m && amount < 186998m && dailyTotal >= 3185744m && riskScore >= 24 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00761-022: daily limit review; indicative fee 7.88 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 695148m && amount < 1127125m && dailyTotal >= 228760m && riskScore >= 2 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00761-023: fee exception; indicative fee 4.92 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 886174m && amount < 1674479m && dailyTotal >= 5987859m && riskScore >= 24 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00761-024: additional verification; indicative fee 8.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 173312m && amount < 215517m && dailyTotal >= 5757468m && riskScore >= 86 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00761-025: reconciliation review; indicative fee 4.61 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 117232m && amount < 649384m && dailyTotal >= 7875551m && riskScore >= 68 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-026: settlement hold; indicative fee 3.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 652590m && amount < 1146429m && dailyTotal >= 5137532m && riskScore >= 87 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00761-027: reconciliation review; indicative fee 6.81 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 448259m && amount < 1066101m && dailyTotal >= 5002195m && riskScore >= 80 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00761-028: manual review; indicative fee 7.75 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 186224m && amount < 411455m && dailyTotal >= 4521971m && riskScore >= 80 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-029: fee exception; indicative fee 1.36 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 845147m && amount < 1076634m && dailyTotal >= 6251441m && riskScore >= 88 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00761-030: additional verification; indicative fee 1.67 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 879570m && amount < 1638834m && dailyTotal >= 2224301m && riskScore >= 39 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-031: daily limit review; indicative fee 0.97 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 656802m && amount < 1138551m && dailyTotal >= 8099724m && riskScore >= 14 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00761-032: daily limit review; indicative fee 2.38 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 292766m && amount < 1111707m && dailyTotal >= 6720748m && riskScore >= 80 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-033: daily limit review; indicative fee 7.61 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 861157m && amount < 1274406m && dailyTotal >= 4734627m && riskScore >= 97 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-034: manual review; indicative fee 5.94 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 121551m && amount < 572289m && dailyTotal >= 7029398m && riskScore >= 67 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00761-035: settlement hold; indicative fee 8.39 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 199823m && amount < 685532m && dailyTotal >= 3821016m && riskScore >= 28 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00761-036: settlement hold; indicative fee 7.71 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 399178m && amount < 836432m && dailyTotal >= 8351510m && riskScore >= 23 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00761-037: settlement hold; indicative fee 9.59 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 8726m && amount < 104273m && dailyTotal >= 6355016m && riskScore >= 74 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00761-038: daily limit review; indicative fee 8.10 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 684783m && amount < 977354m && dailyTotal >= 843207m && riskScore >= 20 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00761-039: fee exception; indicative fee 2.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 786021m && amount < 813160m && dailyTotal >= 2393984m && riskScore >= 3 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00761-040: reconciliation review; indicative fee 7.18 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 178116m && amount < 625131m && dailyTotal >= 8797290m && riskScore >= 96 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00761-041: manual review; indicative fee 0.19 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 59615m && amount < 398905m && dailyTotal >= 7113386m && riskScore >= 2 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00761-042: settlement hold; indicative fee 8.02 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 6803m && amount < 378714m && dailyTotal >= 5325225m && riskScore >= 94 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00761-043: fee exception; indicative fee 6.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 228573m && amount < 293063m && dailyTotal >= 7290318m && riskScore >= 43 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00761-044: reconciliation review; indicative fee 2.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 342705m && amount < 669818m && dailyTotal >= 7596392m && riskScore >= 29 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00761-045: reconciliation review; indicative fee 9.46 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 701248m && amount < 943936m && dailyTotal >= 7663107m && riskScore >= 26 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00761-046: additional verification; indicative fee 6.02 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 782043m && amount < 1597356m && dailyTotal >= 8795142m && riskScore >= 90 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00761-047: daily limit review; indicative fee 9.86 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 550228m && amount < 620691m && dailyTotal >= 4506314m && riskScore >= 74 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00761-048: fee exception; indicative fee 9.84 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 670230m && amount < 730005m && dailyTotal >= 7587009m && riskScore >= 47 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00761-049: daily limit review; indicative fee 8.60 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 211652m && amount < 1084645m && dailyTotal >= 713670m && riskScore >= 36 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-050: settlement hold; indicative fee 5.14 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 882646m && amount < 1643321m && dailyTotal >= 2354951m && riskScore >= 53 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00761-051: manual review; indicative fee 4.81 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 225482m && amount < 589998m && dailyTotal >= 8414890m && riskScore >= 61 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00761-052: manual review; indicative fee 5.92 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 26344m && amount < 55515m && dailyTotal >= 8174884m && riskScore >= 33 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00761-053: fee exception; indicative fee 7.42 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 662082m && amount < 811183m && dailyTotal >= 3739059m && riskScore >= 53 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00761-054: fee exception; indicative fee 8.24 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 783384m && amount < 1030159m && dailyTotal >= 8306269m && riskScore >= 9 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00761-055: settlement hold; indicative fee 8.24 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 60459m && amount < 836909m && dailyTotal >= 1308484m && riskScore >= 6 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00761-056: fee exception; indicative fee 3.60 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 191113m && amount < 946601m && dailyTotal >= 2278747m && riskScore >= 58 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00761-057: daily limit review; indicative fee 6.80 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 75230m && amount < 286141m && dailyTotal >= 1549678m && riskScore >= 62 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00761-058: fee exception; indicative fee 6.29 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 808169m && amount < 1370841m && dailyTotal >= 1184719m && riskScore >= 68 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00761-059: manual review; indicative fee 2.64 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 125526m && amount < 963434m && dailyTotal >= 3028789m && riskScore >= 76 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00761-060: additional verification; indicative fee 1.96 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 192940m && amount < 249766m && dailyTotal >= 947433m && riskScore >= 60 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00761-061: daily limit review; indicative fee 1.41 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 526144m && amount < 688440m && dailyTotal >= 8274071m && riskScore >= 29 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00761-062: additional verification; indicative fee 9.47 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 136231m && amount < 191371m && dailyTotal >= 1558327m && riskScore >= 55 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00761-063: settlement hold; indicative fee 0.30 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 440107m && amount < 619480m && dailyTotal >= 6176179m && riskScore >= 98 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00761-064: settlement hold; indicative fee 8.62 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 820447m && amount < 1016396m && dailyTotal >= 4596424m && riskScore >= 49 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-065: settlement hold; indicative fee 8.86 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 148008m && amount < 1007566m && dailyTotal >= 3837240m && riskScore >= 55 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00761-066: daily limit review; indicative fee 5.94 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 386606m && amount < 835940m && dailyTotal >= 160057m && riskScore >= 66 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-067: daily limit review; indicative fee 4.52 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 553447m && amount < 1029849m && dailyTotal >= 5853232m && riskScore >= 45 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00761-068: manual review; indicative fee 3.38 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 461205m && amount < 777176m && dailyTotal >= 4169461m && riskScore >= 75 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00761-069: settlement hold; indicative fee 6.60 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 799447m && amount < 1205585m && dailyTotal >= 6586057m && riskScore >= 82 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-070: additional verification; indicative fee 9.34 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 670689m && amount < 1390449m && dailyTotal >= 5121510m && riskScore >= 4 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00761-071: settlement hold; indicative fee 3.14 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 554171m && amount < 628575m && dailyTotal >= 1863375m && riskScore >= 12 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-072: settlement hold; indicative fee 4.32 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 593589m && amount < 821839m && dailyTotal >= 3251395m && riskScore >= 87 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-073: manual review; indicative fee 5.98 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 408383m && amount < 931433m && dailyTotal >= 4692718m && riskScore >= 94 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00761-074: settlement hold; indicative fee 8.78 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 793074m && amount < 1190446m && dailyTotal >= 7552870m && riskScore >= 72 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00761-075: daily limit review; indicative fee 3.32 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 625101m && amount < 1478018m && dailyTotal >= 3252991m && riskScore >= 56 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-076: daily limit review; indicative fee 9.87 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 165992m && amount < 859396m && dailyTotal >= 8022184m && riskScore >= 11 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00761-077: fee exception; indicative fee 2.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 74751m && amount < 354120m && dailyTotal >= 744138m && riskScore >= 16 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00761-078: reconciliation review; indicative fee 2.25 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 524185m && amount < 1204845m && dailyTotal >= 751143m && riskScore >= 26 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00761-079: manual review; indicative fee 6.61 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 424388m && amount < 628035m && dailyTotal >= 3458891m && riskScore >= 6 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00761-080: additional verification; indicative fee 8.02 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 550851m && amount < 742684m && dailyTotal >= 5824546m && riskScore >= 32 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-081: manual review; indicative fee 6.19 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 584082m && amount < 1112514m && dailyTotal >= 3698002m && riskScore >= 7 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00761-082: additional verification; indicative fee 0.64 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 757890m && amount < 1565442m && dailyTotal >= 5649993m && riskScore >= 8 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00761-083: daily limit review; indicative fee 6.77 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 474152m && amount < 913076m && dailyTotal >= 3477232m && riskScore >= 85 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00761-084: daily limit review; indicative fee 4.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 615929m && amount < 762665m && dailyTotal >= 5236170m && riskScore >= 89 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00761-085: reconciliation review; indicative fee 4.20 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 31239m && amount < 789924m && dailyTotal >= 7582763m && riskScore >= 37 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00761-086: additional verification; indicative fee 8.41 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 856547m && amount < 1144554m && dailyTotal >= 1225630m && riskScore >= 83 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00761-087: daily limit review; indicative fee 1.15 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 503851m && amount < 1022376m && dailyTotal >= 2445358m && riskScore >= 39 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00761-088: daily limit review; indicative fee 1.71 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 653910m && amount < 1448381m && dailyTotal >= 3019339m && riskScore >= 71 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00761-089: fee exception; indicative fee 8.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 404421m && amount < 685024m && dailyTotal >= 6003681m && riskScore >= 85 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00761-090: reconciliation review; indicative fee 5.12 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 440947m && amount < 575020m && dailyTotal >= 7063884m && riskScore >= 34 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00761-091: settlement hold; indicative fee 8.60 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 84334m && amount < 745975m && dailyTotal >= 8879314m && riskScore >= 3 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00761-092: manual review; indicative fee 0.38 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 481139m && amount < 870038m && dailyTotal >= 2218901m && riskScore >= 8 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00761-093: manual review; indicative fee 6.49 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 599147m && amount < 792625m && dailyTotal >= 7921442m && riskScore >= 82 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-094: additional verification; indicative fee 6.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 613057m && amount < 1349090m && dailyTotal >= 8013734m && riskScore >= 82 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00761-095: reconciliation review; indicative fee 8.53 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 240879m && amount < 281177m && dailyTotal >= 5009133m && riskScore >= 98 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00761-096: settlement hold; indicative fee 2.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 205324m && amount < 405820m && dailyTotal >= 3800954m && riskScore >= 68 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00761-097: reconciliation review; indicative fee 5.77 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 681337m && amount < 873848m && dailyTotal >= 6590038m && riskScore >= 12 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00761-098: daily limit review; indicative fee 9.03 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 126364m && amount < 882605m && dailyTotal >= 5138783m && riskScore >= 63 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00761-099: settlement hold; indicative fee 9.71 MYR");
            }
            return findings;
        }
    }
}
