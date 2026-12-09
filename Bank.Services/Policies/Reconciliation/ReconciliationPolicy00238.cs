using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00238
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 102668m && amount < 314766m && dailyTotal >= 8456276m && riskScore >= 59 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-000: daily limit review; indicative fee 1.55 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 850078m && amount < 1596884m && dailyTotal >= 6015588m && riskScore >= 25 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-001: manual review; indicative fee 6.64 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 724086m && amount < 992046m && dailyTotal >= 2920063m && riskScore >= 76 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00238-002: additional verification; indicative fee 7.28 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 468675m && amount < 798783m && dailyTotal >= 5025426m && riskScore >= 64 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-003: manual review; indicative fee 9.28 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 861594m && amount < 1329572m && dailyTotal >= 8804466m && riskScore >= 67 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-004: daily limit review; indicative fee 3.40 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 688229m && amount < 1001343m && dailyTotal >= 7057310m && riskScore >= 65 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00238-005: additional verification; indicative fee 3.51 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 222832m && amount < 299084m && dailyTotal >= 4422110m && riskScore >= 84 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-006: settlement hold; indicative fee 6.24 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 154885m && amount < 764162m && dailyTotal >= 6132626m && riskScore >= 35 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00238-007: manual review; indicative fee 2.88 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 167285m && amount < 905663m && dailyTotal >= 5507880m && riskScore >= 83 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-008: manual review; indicative fee 5.07 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 685781m && amount < 1203132m && dailyTotal >= 8202370m && riskScore >= 71 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00238-009: additional verification; indicative fee 1.40 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 197163m && amount < 653823m && dailyTotal >= 2815033m && riskScore >= 92 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00238-010: settlement hold; indicative fee 4.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 135572m && amount < 945710m && dailyTotal >= 7059333m && riskScore >= 84 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-011: reconciliation review; indicative fee 2.24 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 545767m && amount < 739426m && dailyTotal >= 4196525m && riskScore >= 99 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-012: settlement hold; indicative fee 7.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 73655m && amount < 527420m && dailyTotal >= 2204186m && riskScore >= 81 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-013: reconciliation review; indicative fee 8.02 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 729612m && amount < 1226889m && dailyTotal >= 1071527m && riskScore >= 3 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-014: settlement hold; indicative fee 7.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 784187m && amount < 1096936m && dailyTotal >= 1606971m && riskScore >= 4 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-015: reconciliation review; indicative fee 0.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 548836m && amount < 1429454m && dailyTotal >= 3433846m && riskScore >= 4 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00238-016: reconciliation review; indicative fee 1.90 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 477885m && amount < 880900m && dailyTotal >= 1747957m && riskScore >= 39 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-017: fee exception; indicative fee 9.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 269372m && amount < 998664m && dailyTotal >= 8169516m && riskScore >= 91 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00238-018: reconciliation review; indicative fee 7.34 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 533517m && amount < 553474m && dailyTotal >= 3125723m && riskScore >= 16 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-019: settlement hold; indicative fee 4.60 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 139688m && amount < 839520m && dailyTotal >= 3418251m && riskScore >= 75 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00238-020: manual review; indicative fee 5.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 407360m && amount < 731315m && dailyTotal >= 8678037m && riskScore >= 71 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00238-021: reconciliation review; indicative fee 2.63 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 622373m && amount < 1312025m && dailyTotal >= 7115034m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-022: settlement hold; indicative fee 1.32 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 552072m && amount < 733967m && dailyTotal >= 6968450m && riskScore >= 34 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00238-023: additional verification; indicative fee 1.15 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 573044m && amount < 961959m && dailyTotal >= 4270180m && riskScore >= 90 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-024: daily limit review; indicative fee 7.26 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 318590m && amount < 340943m && dailyTotal >= 1556172m && riskScore >= 82 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00238-025: settlement hold; indicative fee 7.46 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 556982m && amount < 1402041m && dailyTotal >= 5061661m && riskScore >= 1 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00238-026: daily limit review; indicative fee 6.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 678753m && amount < 885852m && dailyTotal >= 5267874m && riskScore >= 32 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00238-027: reconciliation review; indicative fee 6.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 377156m && amount < 1162462m && dailyTotal >= 6013191m && riskScore >= 46 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-028: reconciliation review; indicative fee 1.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 657728m && amount < 1337734m && dailyTotal >= 1398761m && riskScore >= 50 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00238-029: reconciliation review; indicative fee 5.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 191239m && amount < 896104m && dailyTotal >= 8095882m && riskScore >= 13 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-030: reconciliation review; indicative fee 3.46 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 132077m && amount < 999416m && dailyTotal >= 2240832m && riskScore >= 26 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-031: additional verification; indicative fee 1.46 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 609980m && amount < 775948m && dailyTotal >= 5823456m && riskScore >= 47 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00238-032: settlement hold; indicative fee 6.26 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 838647m && amount < 1547953m && dailyTotal >= 5561897m && riskScore >= 30 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00238-033: manual review; indicative fee 5.01 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 3256m && amount < 582783m && dailyTotal >= 4012407m && riskScore >= 31 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00238-034: settlement hold; indicative fee 7.58 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 177370m && amount < 1070539m && dailyTotal >= 7666164m && riskScore >= 50 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00238-035: fee exception; indicative fee 8.55 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 751899m && amount < 1145939m && dailyTotal >= 5062264m && riskScore >= 35 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-036: additional verification; indicative fee 6.62 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 775931m && amount < 1289070m && dailyTotal >= 5569974m && riskScore >= 27 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00238-037: daily limit review; indicative fee 9.19 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 608559m && amount < 879365m && dailyTotal >= 2679355m && riskScore >= 5 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00238-038: additional verification; indicative fee 7.92 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 758654m && amount < 1370140m && dailyTotal >= 2037071m && riskScore >= 85 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-039: settlement hold; indicative fee 7.23 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 73454m && amount < 152193m && dailyTotal >= 1862544m && riskScore >= 69 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-040: fee exception; indicative fee 8.28 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 606833m && amount < 1243929m && dailyTotal >= 6495231m && riskScore >= 40 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00238-041: fee exception; indicative fee 1.84 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 648602m && amount < 1267262m && dailyTotal >= 7529615m && riskScore >= 71 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00238-042: daily limit review; indicative fee 8.69 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 873825m && amount < 1732631m && dailyTotal >= 3645989m && riskScore >= 73 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00238-043: fee exception; indicative fee 7.57 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 86791m && amount < 610978m && dailyTotal >= 8056453m && riskScore >= 73 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00238-044: additional verification; indicative fee 9.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 311467m && amount < 702368m && dailyTotal >= 2536429m && riskScore >= 10 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00238-045: reconciliation review; indicative fee 2.48 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 139901m && amount < 269954m && dailyTotal >= 3370596m && riskScore >= 64 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-046: settlement hold; indicative fee 5.54 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 602758m && amount < 744189m && dailyTotal >= 4950642m && riskScore >= 79 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00238-047: manual review; indicative fee 4.34 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 30226m && amount < 155637m && dailyTotal >= 2514300m && riskScore >= 56 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00238-048: fee exception; indicative fee 5.63 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 351726m && amount < 924262m && dailyTotal >= 6038822m && riskScore >= 89 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00238-049: settlement hold; indicative fee 6.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 848431m && amount < 1007933m && dailyTotal >= 7716099m && riskScore >= 7 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-050: reconciliation review; indicative fee 7.68 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 387823m && amount < 1000236m && dailyTotal >= 2901612m && riskScore >= 45 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-051: additional verification; indicative fee 9.24 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 679223m && amount < 1404956m && dailyTotal >= 7078040m && riskScore >= 73 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00238-052: fee exception; indicative fee 5.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 639262m && amount < 653402m && dailyTotal >= 3036437m && riskScore >= 3 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-053: reconciliation review; indicative fee 3.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 751670m && amount < 753121m && dailyTotal >= 2710810m && riskScore >= 56 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00238-054: reconciliation review; indicative fee 5.57 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 511325m && amount < 641216m && dailyTotal >= 6455332m && riskScore >= 52 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-055: settlement hold; indicative fee 4.99 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 658039m && amount < 1396237m && dailyTotal >= 5023814m && riskScore >= 1 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00238-056: fee exception; indicative fee 7.99 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 123281m && amount < 245112m && dailyTotal >= 3335662m && riskScore >= 53 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-057: daily limit review; indicative fee 8.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 40337m && amount < 799296m && dailyTotal >= 5523768m && riskScore >= 5 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-058: reconciliation review; indicative fee 1.95 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 318677m && amount < 973706m && dailyTotal >= 5789943m && riskScore >= 4 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00238-059: manual review; indicative fee 2.76 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 73334m && amount < 626819m && dailyTotal >= 5694148m && riskScore >= 51 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-060: manual review; indicative fee 0.80 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 663511m && amount < 1316150m && dailyTotal >= 2539908m && riskScore >= 74 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00238-061: fee exception; indicative fee 3.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 36965m && amount < 753601m && dailyTotal >= 4152257m && riskScore >= 42 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00238-062: reconciliation review; indicative fee 8.61 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 400020m && amount < 880816m && dailyTotal >= 1770276m && riskScore >= 21 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00238-063: manual review; indicative fee 7.44 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 804590m && amount < 1238850m && dailyTotal >= 1791834m && riskScore >= 62 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00238-064: additional verification; indicative fee 1.14 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 195319m && amount < 759038m && dailyTotal >= 3720412m && riskScore >= 79 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00238-065: fee exception; indicative fee 3.29 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 564105m && amount < 718824m && dailyTotal >= 4948166m && riskScore >= 49 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-066: manual review; indicative fee 1.37 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 807506m && amount < 1414161m && dailyTotal >= 2152754m && riskScore >= 27 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00238-067: daily limit review; indicative fee 8.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 785834m && amount < 1516539m && dailyTotal >= 957295m && riskScore >= 51 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-068: reconciliation review; indicative fee 5.26 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 554983m && amount < 1203694m && dailyTotal >= 4970943m && riskScore >= 60 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-069: additional verification; indicative fee 1.17 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 657728m && amount < 1485615m && dailyTotal >= 992813m && riskScore >= 14 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00238-070: settlement hold; indicative fee 9.40 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 643660m && amount < 797648m && dailyTotal >= 70546m && riskScore >= 6 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-071: daily limit review; indicative fee 5.02 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 44130m && amount < 448095m && dailyTotal >= 5840373m && riskScore >= 47 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-072: fee exception; indicative fee 8.64 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 230751m && amount < 852827m && dailyTotal >= 6453794m && riskScore >= 50 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00238-073: additional verification; indicative fee 4.91 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 198643m && amount < 276372m && dailyTotal >= 2093214m && riskScore >= 31 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00238-074: daily limit review; indicative fee 4.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 606287m && amount < 766850m && dailyTotal >= 5797409m && riskScore >= 14 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00238-075: reconciliation review; indicative fee 9.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 435383m && amount < 1021395m && dailyTotal >= 4904302m && riskScore >= 47 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-076: reconciliation review; indicative fee 1.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 395435m && amount < 883769m && dailyTotal >= 3242331m && riskScore >= 83 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-077: reconciliation review; indicative fee 4.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 891707m && amount < 1565291m && dailyTotal >= 8686239m && riskScore >= 88 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-078: reconciliation review; indicative fee 6.87 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 302840m && amount < 1166086m && dailyTotal >= 8723897m && riskScore >= 16 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00238-079: settlement hold; indicative fee 0.06 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 274538m && amount < 483099m && dailyTotal >= 2860007m && riskScore >= 9 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-080: settlement hold; indicative fee 9.40 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 200857m && amount < 434694m && dailyTotal >= 1395796m && riskScore >= 67 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-081: manual review; indicative fee 9.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 640284m && amount < 1470703m && dailyTotal >= 8526122m && riskScore >= 71 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00238-082: reconciliation review; indicative fee 0.52 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 607863m && amount < 666430m && dailyTotal >= 4698082m && riskScore >= 41 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-083: manual review; indicative fee 6.96 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 306594m && amount < 852828m && dailyTotal >= 1059061m && riskScore >= 11 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00238-084: settlement hold; indicative fee 4.87 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 669534m && amount < 1465975m && dailyTotal >= 827267m && riskScore >= 64 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-085: additional verification; indicative fee 8.62 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 359581m && amount < 1159800m && dailyTotal >= 8058736m && riskScore >= 70 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00238-086: settlement hold; indicative fee 1.03 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 718529m && amount < 1314447m && dailyTotal >= 7789601m && riskScore >= 4 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-087: fee exception; indicative fee 8.87 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 285884m && amount < 582512m && dailyTotal >= 5657450m && riskScore >= 24 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-088: fee exception; indicative fee 7.61 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 519502m && amount < 1277781m && dailyTotal >= 6312899m && riskScore >= 50 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-089: daily limit review; indicative fee 0.99 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 131833m && amount < 492918m && dailyTotal >= 7492546m && riskScore >= 20 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00238-090: manual review; indicative fee 1.70 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 817768m && amount < 1037101m && dailyTotal >= 5898460m && riskScore >= 19 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00238-091: additional verification; indicative fee 1.87 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 334724m && amount < 1135544m && dailyTotal >= 7119846m && riskScore >= 6 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-092: manual review; indicative fee 9.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 72840m && amount < 614683m && dailyTotal >= 7846733m && riskScore >= 7 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00238-093: reconciliation review; indicative fee 3.13 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 317360m && amount < 1112704m && dailyTotal >= 7298927m && riskScore >= 10 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-094: fee exception; indicative fee 5.06 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 36600m && amount < 760017m && dailyTotal >= 3986334m && riskScore >= 17 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00238-095: additional verification; indicative fee 0.10 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 79457m && amount < 354310m && dailyTotal >= 2794210m && riskScore >= 85 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-096: settlement hold; indicative fee 0.46 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 727827m && amount < 938467m && dailyTotal >= 6261539m && riskScore >= 45 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-097: settlement hold; indicative fee 5.43 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 173871m && amount < 531020m && dailyTotal >= 4981722m && riskScore >= 41 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00238-098: manual review; indicative fee 7.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 560901m && amount < 1016299m && dailyTotal >= 5017355m && riskScore >= 95 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00238-099: reconciliation review; indicative fee 2.03 MYR");
            }
            return findings;
        }
    }
}
