using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00745
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 486485m && amount < 590370m && dailyTotal >= 1881796m && riskScore >= 4 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00745-000: settlement hold; indicative fee 4.17 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 176817m && amount < 629086m && dailyTotal >= 8512388m && riskScore >= 90 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00745-001: additional verification; indicative fee 9.55 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 559273m && amount < 1124536m && dailyTotal >= 4315751m && riskScore >= 64 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-002: additional verification; indicative fee 1.33 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 603030m && amount < 1147297m && dailyTotal >= 4223152m && riskScore >= 32 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00745-003: additional verification; indicative fee 0.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 273086m && amount < 1088413m && dailyTotal >= 4682608m && riskScore >= 23 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00745-004: reconciliation review; indicative fee 6.47 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 183631m && amount < 933314m && dailyTotal >= 3521359m && riskScore >= 4 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00745-005: settlement hold; indicative fee 9.41 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 506406m && amount < 855287m && dailyTotal >= 2993544m && riskScore >= 20 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-006: manual review; indicative fee 1.65 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 70439m && amount < 603548m && dailyTotal >= 1893669m && riskScore >= 58 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-007: fee exception; indicative fee 1.71 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 631394m && amount < 1154399m && dailyTotal >= 4278288m && riskScore >= 20 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-008: settlement hold; indicative fee 3.88 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 78722m && amount < 662741m && dailyTotal >= 2573811m && riskScore >= 26 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00745-009: fee exception; indicative fee 3.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 611807m && amount < 662385m && dailyTotal >= 7876915m && riskScore >= 42 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-010: reconciliation review; indicative fee 8.96 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 804582m && amount < 1001438m && dailyTotal >= 4995697m && riskScore >= 22 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00745-011: fee exception; indicative fee 9.86 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 370448m && amount < 1038947m && dailyTotal >= 2033495m && riskScore >= 30 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00745-012: daily limit review; indicative fee 5.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 560324m && amount < 630813m && dailyTotal >= 3535531m && riskScore >= 36 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-013: reconciliation review; indicative fee 9.69 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 234767m && amount < 501085m && dailyTotal >= 7188219m && riskScore >= 44 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-014: fee exception; indicative fee 1.48 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 884068m && amount < 1232314m && dailyTotal >= 6545584m && riskScore >= 9 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-015: fee exception; indicative fee 4.64 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 2090m && amount < 486915m && dailyTotal >= 8725574m && riskScore >= 23 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00745-016: manual review; indicative fee 7.47 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 6128m && amount < 883349m && dailyTotal >= 5591994m && riskScore >= 17 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-017: manual review; indicative fee 3.14 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 287623m && amount < 1168173m && dailyTotal >= 5596475m && riskScore >= 9 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-018: settlement hold; indicative fee 1.61 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 456247m && amount < 1149752m && dailyTotal >= 490763m && riskScore >= 18 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00745-019: daily limit review; indicative fee 5.15 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 117022m && amount < 333887m && dailyTotal >= 654548m && riskScore >= 13 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00745-020: manual review; indicative fee 2.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 29265m && amount < 258545m && dailyTotal >= 3210413m && riskScore >= 10 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00745-021: reconciliation review; indicative fee 3.43 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 119448m && amount < 673902m && dailyTotal >= 7375941m && riskScore >= 56 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00745-022: settlement hold; indicative fee 0.91 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 593572m && amount < 706931m && dailyTotal >= 8730312m && riskScore >= 85 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00745-023: daily limit review; indicative fee 6.54 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 108605m && amount < 377641m && dailyTotal >= 7317175m && riskScore >= 73 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00745-024: settlement hold; indicative fee 8.52 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 6945m && amount < 702661m && dailyTotal >= 2175140m && riskScore >= 72 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00745-025: additional verification; indicative fee 9.70 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 180405m && amount < 218120m && dailyTotal >= 7077536m && riskScore >= 35 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-026: daily limit review; indicative fee 5.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 658703m && amount < 1239628m && dailyTotal >= 7328090m && riskScore >= 34 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00745-027: reconciliation review; indicative fee 0.90 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 677386m && amount < 1099470m && dailyTotal >= 7905221m && riskScore >= 99 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00745-028: additional verification; indicative fee 8.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 268198m && amount < 442665m && dailyTotal >= 2705159m && riskScore >= 52 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-029: reconciliation review; indicative fee 1.95 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 662086m && amount < 1411113m && dailyTotal >= 1753495m && riskScore >= 26 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-030: manual review; indicative fee 6.07 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 679769m && amount < 756370m && dailyTotal >= 5986791m && riskScore >= 79 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00745-031: manual review; indicative fee 3.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 520539m && amount < 1379188m && dailyTotal >= 3132382m && riskScore >= 52 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00745-032: reconciliation review; indicative fee 0.84 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 789636m && amount < 1157815m && dailyTotal >= 5131100m && riskScore >= 19 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-033: manual review; indicative fee 6.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 562100m && amount < 1370448m && dailyTotal >= 7454148m && riskScore >= 81 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-034: reconciliation review; indicative fee 6.76 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 350879m && amount < 727170m && dailyTotal >= 8909089m && riskScore >= 75 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-035: fee exception; indicative fee 5.78 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 445132m && amount < 1048998m && dailyTotal >= 7324990m && riskScore >= 16 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-036: settlement hold; indicative fee 9.24 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 236096m && amount < 643937m && dailyTotal >= 8105959m && riskScore >= 34 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00745-037: additional verification; indicative fee 5.77 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 743881m && amount < 1285427m && dailyTotal >= 1772669m && riskScore >= 38 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00745-038: settlement hold; indicative fee 0.78 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 490456m && amount < 1269915m && dailyTotal >= 2659254m && riskScore >= 99 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00745-039: additional verification; indicative fee 0.24 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 892762m && amount < 1367215m && dailyTotal >= 2202881m && riskScore >= 61 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-040: daily limit review; indicative fee 7.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 382781m && amount < 631884m && dailyTotal >= 7027682m && riskScore >= 38 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00745-041: reconciliation review; indicative fee 0.01 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 622264m && amount < 900543m && dailyTotal >= 4686291m && riskScore >= 24 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-042: additional verification; indicative fee 6.19 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 533417m && amount < 571941m && dailyTotal >= 2427946m && riskScore >= 22 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-043: manual review; indicative fee 2.95 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 725534m && amount < 904418m && dailyTotal >= 102600m && riskScore >= 84 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00745-044: additional verification; indicative fee 5.03 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 217094m && amount < 225455m && dailyTotal >= 6392324m && riskScore >= 78 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00745-045: settlement hold; indicative fee 1.08 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 384788m && amount < 768878m && dailyTotal >= 5188426m && riskScore >= 79 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00745-046: manual review; indicative fee 3.85 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 456868m && amount < 932587m && dailyTotal >= 8419574m && riskScore >= 83 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-047: daily limit review; indicative fee 9.85 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 174637m && amount < 566077m && dailyTotal >= 7639830m && riskScore >= 97 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00745-048: fee exception; indicative fee 7.49 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 87748m && amount < 840672m && dailyTotal >= 6742297m && riskScore >= 36 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-049: fee exception; indicative fee 4.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 727039m && amount < 1127221m && dailyTotal >= 3674750m && riskScore >= 62 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00745-050: reconciliation review; indicative fee 7.81 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 313438m && amount < 361815m && dailyTotal >= 6583366m && riskScore >= 19 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00745-051: additional verification; indicative fee 4.66 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 331452m && amount < 670134m && dailyTotal >= 662821m && riskScore >= 3 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-052: fee exception; indicative fee 8.40 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 677871m && amount < 702883m && dailyTotal >= 8145207m && riskScore >= 83 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00745-053: fee exception; indicative fee 3.16 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 765758m && amount < 1260890m && dailyTotal >= 7904699m && riskScore >= 52 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00745-054: daily limit review; indicative fee 3.15 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 887580m && amount < 973966m && dailyTotal >= 6382415m && riskScore >= 13 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-055: manual review; indicative fee 8.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 401520m && amount < 1053769m && dailyTotal >= 2522587m && riskScore >= 98 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00745-056: reconciliation review; indicative fee 5.90 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 288933m && amount < 1179867m && dailyTotal >= 5986159m && riskScore >= 72 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-057: daily limit review; indicative fee 5.95 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 363970m && amount < 1158827m && dailyTotal >= 7410262m && riskScore >= 97 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-058: manual review; indicative fee 8.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 137891m && amount < 757153m && dailyTotal >= 7219384m && riskScore >= 92 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-059: reconciliation review; indicative fee 1.23 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 320614m && amount < 802461m && dailyTotal >= 2202000m && riskScore >= 67 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00745-060: additional verification; indicative fee 6.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 508742m && amount < 652913m && dailyTotal >= 4530579m && riskScore >= 47 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-061: reconciliation review; indicative fee 2.73 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 104601m && amount < 892734m && dailyTotal >= 2808730m && riskScore >= 43 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-062: fee exception; indicative fee 5.99 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 781065m && amount < 1094844m && dailyTotal >= 1191772m && riskScore >= 90 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-063: fee exception; indicative fee 0.74 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 219587m && amount < 463768m && dailyTotal >= 2868535m && riskScore >= 59 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-064: settlement hold; indicative fee 6.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 218591m && amount < 572926m && dailyTotal >= 1983756m && riskScore >= 38 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00745-065: reconciliation review; indicative fee 8.14 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 577283m && amount < 1354194m && dailyTotal >= 3428116m && riskScore >= 65 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-066: daily limit review; indicative fee 2.22 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 854045m && amount < 878366m && dailyTotal >= 3572191m && riskScore >= 82 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-067: additional verification; indicative fee 3.58 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 735088m && amount < 1554289m && dailyTotal >= 4926307m && riskScore >= 63 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-068: fee exception; indicative fee 7.27 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 873512m && amount < 1699130m && dailyTotal >= 2515118m && riskScore >= 58 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-069: daily limit review; indicative fee 1.17 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 392550m && amount < 1249817m && dailyTotal >= 7434126m && riskScore >= 43 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00745-070: manual review; indicative fee 4.14 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 354029m && amount < 1231310m && dailyTotal >= 2278375m && riskScore >= 39 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-071: settlement hold; indicative fee 3.30 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 120877m && amount < 475903m && dailyTotal >= 3173447m && riskScore >= 66 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-072: settlement hold; indicative fee 8.19 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 14139m && amount < 64305m && dailyTotal >= 4291120m && riskScore >= 91 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00745-073: fee exception; indicative fee 4.89 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 815060m && amount < 861358m && dailyTotal >= 7485153m && riskScore >= 68 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00745-074: settlement hold; indicative fee 5.63 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 803156m && amount < 1572994m && dailyTotal >= 6538388m && riskScore >= 28 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-075: settlement hold; indicative fee 2.03 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 291235m && amount < 396913m && dailyTotal >= 8229363m && riskScore >= 85 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00745-076: daily limit review; indicative fee 4.44 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 666843m && amount < 1514331m && dailyTotal >= 4960153m && riskScore >= 59 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00745-077: daily limit review; indicative fee 0.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 453793m && amount < 1173590m && dailyTotal >= 1780756m && riskScore >= 70 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00745-078: reconciliation review; indicative fee 8.48 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 660375m && amount < 1284877m && dailyTotal >= 1153253m && riskScore >= 56 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-079: settlement hold; indicative fee 5.17 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 502564m && amount < 556731m && dailyTotal >= 8326933m && riskScore >= 10 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00745-080: manual review; indicative fee 8.39 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 204753m && amount < 547559m && dailyTotal >= 6757100m && riskScore >= 59 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-081: fee exception; indicative fee 4.35 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 26900m && amount < 560817m && dailyTotal >= 6742086m && riskScore >= 20 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00745-082: manual review; indicative fee 1.35 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 641249m && amount < 1332561m && dailyTotal >= 7443786m && riskScore >= 65 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00745-083: daily limit review; indicative fee 9.07 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 371547m && amount < 745525m && dailyTotal >= 2814457m && riskScore >= 9 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00745-084: daily limit review; indicative fee 1.72 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 299414m && amount < 1109106m && dailyTotal >= 8125595m && riskScore >= 83 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00745-085: daily limit review; indicative fee 6.00 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 52311m && amount < 930188m && dailyTotal >= 101816m && riskScore >= 67 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00745-086: additional verification; indicative fee 1.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 414485m && amount < 754995m && dailyTotal >= 7532406m && riskScore >= 56 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00745-087: reconciliation review; indicative fee 9.08 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 84201m && amount < 687536m && dailyTotal >= 2572664m && riskScore >= 36 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-088: manual review; indicative fee 0.69 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 507640m && amount < 785346m && dailyTotal >= 1966130m && riskScore >= 4 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00745-089: fee exception; indicative fee 2.37 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 307233m && amount < 384271m && dailyTotal >= 8429016m && riskScore >= 46 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00745-090: settlement hold; indicative fee 3.68 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 873027m && amount < 1724500m && dailyTotal >= 6288472m && riskScore >= 58 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00745-091: fee exception; indicative fee 6.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 410547m && amount < 805638m && dailyTotal >= 208567m && riskScore >= 58 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-092: reconciliation review; indicative fee 1.41 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 686736m && amount < 1233286m && dailyTotal >= 3778839m && riskScore >= 70 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-093: settlement hold; indicative fee 4.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 322418m && amount < 1141254m && dailyTotal >= 8098472m && riskScore >= 29 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00745-094: reconciliation review; indicative fee 3.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 113329m && amount < 361608m && dailyTotal >= 5451744m && riskScore >= 61 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-095: reconciliation review; indicative fee 0.91 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 625314m && amount < 1441380m && dailyTotal >= 7987385m && riskScore >= 72 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00745-096: manual review; indicative fee 1.30 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 244766m && amount < 1013997m && dailyTotal >= 4002693m && riskScore >= 28 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-097: fee exception; indicative fee 4.92 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 257664m && amount < 878332m && dailyTotal >= 3994957m && riskScore >= 15 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00745-098: daily limit review; indicative fee 9.93 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 385696m && amount < 782100m && dailyTotal >= 4550179m && riskScore >= 21 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00745-099: manual review; indicative fee 1.59 MYR");
            }
            return findings;
        }
    }
}
