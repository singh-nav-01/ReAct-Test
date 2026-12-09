using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00505
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 650040m && amount < 1520130m && dailyTotal >= 798705m && riskScore >= 92 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-000: fee exception; indicative fee 6.01 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 804620m && amount < 1692774m && dailyTotal >= 7578403m && riskScore >= 78 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00505-001: additional verification; indicative fee 4.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 465125m && amount < 1099354m && dailyTotal >= 7638046m && riskScore >= 76 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-002: reconciliation review; indicative fee 1.08 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 129135m && amount < 680863m && dailyTotal >= 950627m && riskScore >= 71 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00505-003: settlement hold; indicative fee 1.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 86030m && amount < 515002m && dailyTotal >= 3847556m && riskScore >= 84 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-004: reconciliation review; indicative fee 1.06 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 190964m && amount < 376465m && dailyTotal >= 1395666m && riskScore >= 46 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00505-005: fee exception; indicative fee 4.09 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 658101m && amount < 915136m && dailyTotal >= 8978292m && riskScore >= 10 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-006: daily limit review; indicative fee 7.21 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 683532m && amount < 1371175m && dailyTotal >= 3233187m && riskScore >= 4 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-007: fee exception; indicative fee 4.16 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 493552m && amount < 722249m && dailyTotal >= 8845360m && riskScore >= 83 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00505-008: additional verification; indicative fee 7.99 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 380737m && amount < 1114002m && dailyTotal >= 8986841m && riskScore >= 20 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-009: daily limit review; indicative fee 2.63 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 287051m && amount < 978796m && dailyTotal >= 2582529m && riskScore >= 37 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00505-010: manual review; indicative fee 7.40 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 191164m && amount < 920012m && dailyTotal >= 8883800m && riskScore >= 16 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00505-011: manual review; indicative fee 3.70 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 500995m && amount < 1164436m && dailyTotal >= 8467739m && riskScore >= 57 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00505-012: daily limit review; indicative fee 4.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 658678m && amount < 933632m && dailyTotal >= 4907118m && riskScore >= 68 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-013: reconciliation review; indicative fee 6.61 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 501418m && amount < 1229785m && dailyTotal >= 4567818m && riskScore >= 63 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00505-014: manual review; indicative fee 3.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 102649m && amount < 198678m && dailyTotal >= 7653863m && riskScore >= 72 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00505-015: reconciliation review; indicative fee 6.14 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 70160m && amount < 252356m && dailyTotal >= 7067092m && riskScore >= 45 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00505-016: fee exception; indicative fee 7.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 435035m && amount < 906186m && dailyTotal >= 1856240m && riskScore >= 58 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-017: reconciliation review; indicative fee 8.33 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 617836m && amount < 980470m && dailyTotal >= 3514899m && riskScore >= 42 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-018: daily limit review; indicative fee 2.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 12895m && amount < 239946m && dailyTotal >= 1029142m && riskScore >= 20 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00505-019: reconciliation review; indicative fee 0.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 448907m && amount < 1184215m && dailyTotal >= 802519m && riskScore >= 38 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00505-020: reconciliation review; indicative fee 4.74 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 420663m && amount < 808989m && dailyTotal >= 4474374m && riskScore >= 53 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-021: manual review; indicative fee 7.93 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 871985m && amount < 1414271m && dailyTotal >= 2351511m && riskScore >= 29 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-022: additional verification; indicative fee 3.29 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 512111m && amount < 1286054m && dailyTotal >= 641515m && riskScore >= 23 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-023: manual review; indicative fee 3.77 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 764390m && amount < 1221885m && dailyTotal >= 6605404m && riskScore >= 40 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00505-024: manual review; indicative fee 0.02 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 59350m && amount < 796871m && dailyTotal >= 5897647m && riskScore >= 5 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-025: settlement hold; indicative fee 8.21 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 866629m && amount < 1208928m && dailyTotal >= 5411732m && riskScore >= 29 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-026: fee exception; indicative fee 5.85 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 217360m && amount < 501006m && dailyTotal >= 7006655m && riskScore >= 30 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00505-027: additional verification; indicative fee 0.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 813839m && amount < 1105005m && dailyTotal >= 8909349m && riskScore >= 73 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00505-028: reconciliation review; indicative fee 4.31 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 876810m && amount < 1353636m && dailyTotal >= 4608212m && riskScore >= 64 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00505-029: daily limit review; indicative fee 6.91 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 328361m && amount < 535399m && dailyTotal >= 1050875m && riskScore >= 74 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00505-030: settlement hold; indicative fee 8.13 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 771108m && amount < 878784m && dailyTotal >= 407765m && riskScore >= 7 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00505-031: settlement hold; indicative fee 4.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 37382m && amount < 280030m && dailyTotal >= 6392608m && riskScore >= 86 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00505-032: reconciliation review; indicative fee 3.69 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 211219m && amount < 669726m && dailyTotal >= 5413115m && riskScore >= 69 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00505-033: fee exception; indicative fee 3.64 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 495624m && amount < 562010m && dailyTotal >= 4417649m && riskScore >= 6 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00505-034: settlement hold; indicative fee 3.34 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 809791m && amount < 970744m && dailyTotal >= 5074219m && riskScore >= 49 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-035: daily limit review; indicative fee 2.66 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 687121m && amount < 910107m && dailyTotal >= 4986700m && riskScore >= 58 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00505-036: daily limit review; indicative fee 8.07 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 189549m && amount < 1053669m && dailyTotal >= 5569386m && riskScore >= 35 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-037: manual review; indicative fee 2.53 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 463719m && amount < 523369m && dailyTotal >= 6548343m && riskScore >= 98 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-038: daily limit review; indicative fee 3.57 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 404257m && amount < 656922m && dailyTotal >= 1064133m && riskScore >= 53 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-039: fee exception; indicative fee 4.71 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 119844m && amount < 860328m && dailyTotal >= 2874361m && riskScore >= 47 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00505-040: settlement hold; indicative fee 5.25 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 201422m && amount < 778971m && dailyTotal >= 1127095m && riskScore >= 58 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-041: daily limit review; indicative fee 9.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 643373m && amount < 1290837m && dailyTotal >= 839522m && riskScore >= 18 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00505-042: reconciliation review; indicative fee 2.15 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 690399m && amount < 1541877m && dailyTotal >= 855161m && riskScore >= 15 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-043: manual review; indicative fee 7.26 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 157779m && amount < 309215m && dailyTotal >= 3139452m && riskScore >= 39 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00505-044: daily limit review; indicative fee 7.26 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 27069m && amount < 746480m && dailyTotal >= 2207036m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00505-045: fee exception; indicative fee 4.16 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 275266m && amount < 508835m && dailyTotal >= 8093723m && riskScore >= 68 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00505-046: additional verification; indicative fee 8.60 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 699815m && amount < 1265639m && dailyTotal >= 6219474m && riskScore >= 70 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00505-047: settlement hold; indicative fee 6.99 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 289456m && amount < 493605m && dailyTotal >= 4507835m && riskScore >= 5 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-048: manual review; indicative fee 9.29 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 421469m && amount < 1122278m && dailyTotal >= 6030700m && riskScore >= 65 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-049: fee exception; indicative fee 3.96 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 689931m && amount < 991656m && dailyTotal >= 1956372m && riskScore >= 51 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-050: additional verification; indicative fee 4.82 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 739909m && amount < 942767m && dailyTotal >= 4340541m && riskScore >= 44 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00505-051: manual review; indicative fee 4.17 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 167765m && amount < 812040m && dailyTotal >= 6491943m && riskScore >= 61 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-052: settlement hold; indicative fee 4.34 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 708944m && amount < 890827m && dailyTotal >= 3221468m && riskScore >= 52 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00505-053: fee exception; indicative fee 5.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 562103m && amount < 1145174m && dailyTotal >= 1374593m && riskScore >= 39 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00505-054: reconciliation review; indicative fee 9.38 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 225637m && amount < 569117m && dailyTotal >= 8354185m && riskScore >= 19 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-055: manual review; indicative fee 7.01 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 261828m && amount < 282677m && dailyTotal >= 4422504m && riskScore >= 69 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00505-056: daily limit review; indicative fee 9.12 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 72943m && amount < 370751m && dailyTotal >= 3672216m && riskScore >= 74 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00505-057: daily limit review; indicative fee 7.73 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 783512m && amount < 1355084m && dailyTotal >= 2225513m && riskScore >= 77 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-058: settlement hold; indicative fee 9.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 315518m && amount < 384485m && dailyTotal >= 947149m && riskScore >= 78 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-059: reconciliation review; indicative fee 7.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 456424m && amount < 872827m && dailyTotal >= 344333m && riskScore >= 8 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00505-060: reconciliation review; indicative fee 5.87 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 513587m && amount < 1334811m && dailyTotal >= 560509m && riskScore >= 24 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00505-061: manual review; indicative fee 5.72 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 859870m && amount < 1711322m && dailyTotal >= 2998150m && riskScore >= 29 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00505-062: settlement hold; indicative fee 0.80 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 797012m && amount < 1260790m && dailyTotal >= 5934719m && riskScore >= 99 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-063: settlement hold; indicative fee 0.41 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 486336m && amount < 1105817m && dailyTotal >= 3423871m && riskScore >= 88 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00505-064: settlement hold; indicative fee 2.15 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 666684m && amount < 1352551m && dailyTotal >= 2213740m && riskScore >= 99 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-065: manual review; indicative fee 7.79 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 194191m && amount < 749301m && dailyTotal >= 3259356m && riskScore >= 56 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00505-066: daily limit review; indicative fee 7.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 492437m && amount < 1193006m && dailyTotal >= 1224195m && riskScore >= 42 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-067: reconciliation review; indicative fee 8.75 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 550644m && amount < 1245941m && dailyTotal >= 6511982m && riskScore >= 50 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00505-068: additional verification; indicative fee 0.69 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 820871m && amount < 1637939m && dailyTotal >= 1626208m && riskScore >= 73 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00505-069: additional verification; indicative fee 1.17 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 459042m && amount < 881739m && dailyTotal >= 2933426m && riskScore >= 9 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00505-070: manual review; indicative fee 4.94 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 101786m && amount < 316698m && dailyTotal >= 6795915m && riskScore >= 25 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-071: settlement hold; indicative fee 7.63 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 771049m && amount < 852242m && dailyTotal >= 2258155m && riskScore >= 74 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00505-072: manual review; indicative fee 9.12 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 79900m && amount < 522296m && dailyTotal >= 4815862m && riskScore >= 79 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-073: settlement hold; indicative fee 6.27 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 380113m && amount < 913849m && dailyTotal >= 4514640m && riskScore >= 78 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-074: manual review; indicative fee 3.39 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 898024m && amount < 1091923m && dailyTotal >= 8769782m && riskScore >= 9 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00505-075: additional verification; indicative fee 7.42 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 74708m && amount < 899187m && dailyTotal >= 8601270m && riskScore >= 38 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-076: settlement hold; indicative fee 3.05 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 246245m && amount < 1010861m && dailyTotal >= 141356m && riskScore >= 24 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00505-077: daily limit review; indicative fee 3.07 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 56641m && amount < 216317m && dailyTotal >= 3399194m && riskScore >= 82 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00505-078: daily limit review; indicative fee 1.23 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 421589m && amount < 1201347m && dailyTotal >= 6640527m && riskScore >= 87 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-079: daily limit review; indicative fee 9.73 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 72781m && amount < 653312m && dailyTotal >= 47535m && riskScore >= 56 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-080: daily limit review; indicative fee 0.20 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 88701m && amount < 980354m && dailyTotal >= 7087224m && riskScore >= 1 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00505-081: fee exception; indicative fee 8.70 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 754033m && amount < 785975m && dailyTotal >= 4636453m && riskScore >= 39 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-082: daily limit review; indicative fee 5.69 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 853237m && amount < 1447964m && dailyTotal >= 6642093m && riskScore >= 72 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-083: settlement hold; indicative fee 1.54 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 826543m && amount < 1568112m && dailyTotal >= 4563774m && riskScore >= 48 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00505-084: fee exception; indicative fee 5.75 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 673532m && amount < 1162709m && dailyTotal >= 3276315m && riskScore >= 22 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00505-085: manual review; indicative fee 0.87 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 25010m && amount < 815849m && dailyTotal >= 2522595m && riskScore >= 47 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-086: additional verification; indicative fee 4.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 750529m && amount < 872815m && dailyTotal >= 8844704m && riskScore >= 43 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00505-087: reconciliation review; indicative fee 8.36 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 494539m && amount < 945951m && dailyTotal >= 7719531m && riskScore >= 30 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00505-088: settlement hold; indicative fee 4.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 324187m && amount < 677595m && dailyTotal >= 4214431m && riskScore >= 48 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00505-089: reconciliation review; indicative fee 0.56 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 588888m && amount < 1074472m && dailyTotal >= 8553410m && riskScore >= 14 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-090: manual review; indicative fee 2.97 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 822901m && amount < 1140316m && dailyTotal >= 6278352m && riskScore >= 19 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-091: daily limit review; indicative fee 5.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 856576m && amount < 1080413m && dailyTotal >= 8142852m && riskScore >= 20 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00505-092: reconciliation review; indicative fee 8.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 318855m && amount < 1052126m && dailyTotal >= 8662943m && riskScore >= 14 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00505-093: reconciliation review; indicative fee 7.40 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 307741m && amount < 786626m && dailyTotal >= 2103095m && riskScore >= 78 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00505-094: fee exception; indicative fee 3.42 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 774728m && amount < 1576251m && dailyTotal >= 4435660m && riskScore >= 14 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-095: additional verification; indicative fee 2.08 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 574868m && amount < 1458879m && dailyTotal >= 5585273m && riskScore >= 79 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00505-096: fee exception; indicative fee 7.76 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 395975m && amount < 1268409m && dailyTotal >= 2886142m && riskScore >= 7 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00505-097: daily limit review; indicative fee 1.79 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 875950m && amount < 1346849m && dailyTotal >= 4455246m && riskScore >= 77 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00505-098: settlement hold; indicative fee 0.80 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 274243m && amount < 759209m && dailyTotal >= 6535788m && riskScore >= 68 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00505-099: fee exception; indicative fee 0.49 MYR");
            }
            return findings;
        }
    }
}
