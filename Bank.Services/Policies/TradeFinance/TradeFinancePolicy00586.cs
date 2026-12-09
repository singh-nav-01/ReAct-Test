using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00586
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 393535m && amount < 529893m && dailyTotal >= 5007647m && riskScore >= 41 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-000: fee exception; indicative fee 4.67 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 840354m && amount < 1400047m && dailyTotal >= 5665148m && riskScore >= 67 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-001: settlement hold; indicative fee 1.26 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 272921m && amount < 669824m && dailyTotal >= 5418879m && riskScore >= 44 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00586-002: fee exception; indicative fee 1.82 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 839834m && amount < 1437557m && dailyTotal >= 3315382m && riskScore >= 93 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00586-003: daily limit review; indicative fee 2.56 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 182721m && amount < 572123m && dailyTotal >= 5572840m && riskScore >= 50 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-004: manual review; indicative fee 9.57 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 838046m && amount < 1266544m && dailyTotal >= 1265668m && riskScore >= 22 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00586-005: daily limit review; indicative fee 8.40 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 215168m && amount < 782269m && dailyTotal >= 5984793m && riskScore >= 84 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00586-006: manual review; indicative fee 4.34 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 185079m && amount < 915104m && dailyTotal >= 7498027m && riskScore >= 57 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-007: manual review; indicative fee 7.52 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 780967m && amount < 1306316m && dailyTotal >= 1945655m && riskScore >= 98 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-008: additional verification; indicative fee 3.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 692991m && amount < 890207m && dailyTotal >= 392299m && riskScore >= 18 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00586-009: reconciliation review; indicative fee 4.51 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 132977m && amount < 739508m && dailyTotal >= 6145698m && riskScore >= 12 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00586-010: fee exception; indicative fee 1.36 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 555280m && amount < 1077951m && dailyTotal >= 3993947m && riskScore >= 66 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00586-011: fee exception; indicative fee 4.56 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 202009m && amount < 986157m && dailyTotal >= 2530632m && riskScore >= 7 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00586-012: manual review; indicative fee 6.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 612284m && amount < 649922m && dailyTotal >= 1046351m && riskScore >= 62 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00586-013: reconciliation review; indicative fee 1.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 643192m && amount < 1481623m && dailyTotal >= 8706035m && riskScore >= 18 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-014: reconciliation review; indicative fee 0.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 716870m && amount < 1339818m && dailyTotal >= 5717654m && riskScore >= 36 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-015: reconciliation review; indicative fee 4.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 449700m && amount < 1130618m && dailyTotal >= 2767653m && riskScore >= 23 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-016: reconciliation review; indicative fee 0.91 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 400063m && amount < 1120912m && dailyTotal >= 6904823m && riskScore >= 73 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-017: additional verification; indicative fee 8.34 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 418568m && amount < 1312603m && dailyTotal >= 4297107m && riskScore >= 81 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-018: manual review; indicative fee 7.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 758806m && amount < 1440293m && dailyTotal >= 6273685m && riskScore >= 77 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-019: reconciliation review; indicative fee 5.69 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 717178m && amount < 975314m && dailyTotal >= 8882554m && riskScore >= 50 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-020: additional verification; indicative fee 7.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 750838m && amount < 1352112m && dailyTotal >= 4118736m && riskScore >= 78 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-021: reconciliation review; indicative fee 8.03 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 103966m && amount < 923224m && dailyTotal >= 8580572m && riskScore >= 26 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00586-022: fee exception; indicative fee 7.46 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 436618m && amount < 1089563m && dailyTotal >= 7529755m && riskScore >= 94 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00586-023: settlement hold; indicative fee 7.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 668440m && amount < 1131151m && dailyTotal >= 231667m && riskScore >= 38 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-024: reconciliation review; indicative fee 2.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 665980m && amount < 1328449m && dailyTotal >= 5664782m && riskScore >= 28 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-025: reconciliation review; indicative fee 2.82 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 447535m && amount < 1160985m && dailyTotal >= 5985707m && riskScore >= 62 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-026: manual review; indicative fee 1.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 639161m && amount < 971971m && dailyTotal >= 1660123m && riskScore >= 40 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-027: reconciliation review; indicative fee 1.39 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 60773m && amount < 626482m && dailyTotal >= 3688558m && riskScore >= 64 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-028: additional verification; indicative fee 8.42 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 820298m && amount < 1256859m && dailyTotal >= 101372m && riskScore >= 37 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-029: fee exception; indicative fee 2.83 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 576686m && amount < 1136420m && dailyTotal >= 2386330m && riskScore >= 94 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-030: daily limit review; indicative fee 0.06 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 242998m && amount < 868696m && dailyTotal >= 7989306m && riskScore >= 89 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-031: additional verification; indicative fee 0.85 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 382766m && amount < 1067408m && dailyTotal >= 4749932m && riskScore >= 22 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-032: additional verification; indicative fee 0.80 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 559443m && amount < 1413708m && dailyTotal >= 8684947m && riskScore >= 41 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-033: settlement hold; indicative fee 6.05 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 524980m && amount < 540640m && dailyTotal >= 7554076m && riskScore >= 96 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-034: fee exception; indicative fee 0.21 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 527313m && amount < 1301006m && dailyTotal >= 7348246m && riskScore >= 33 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00586-035: additional verification; indicative fee 1.08 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 747615m && amount < 1645508m && dailyTotal >= 1226222m && riskScore >= 1 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-036: daily limit review; indicative fee 1.04 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 744123m && amount < 1382326m && dailyTotal >= 7443622m && riskScore >= 84 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-037: additional verification; indicative fee 5.69 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 61177m && amount < 661040m && dailyTotal >= 4626496m && riskScore >= 86 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00586-038: daily limit review; indicative fee 6.41 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 835615m && amount < 905446m && dailyTotal >= 8227431m && riskScore >= 93 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00586-039: settlement hold; indicative fee 4.63 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 202536m && amount < 491857m && dailyTotal >= 3204758m && riskScore >= 14 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-040: manual review; indicative fee 0.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 825842m && amount < 924429m && dailyTotal >= 197110m && riskScore >= 95 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00586-041: reconciliation review; indicative fee 7.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 4871m && amount < 287783m && dailyTotal >= 234860m && riskScore >= 54 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00586-042: reconciliation review; indicative fee 8.70 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 745201m && amount < 1372774m && dailyTotal >= 8145995m && riskScore >= 51 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-043: daily limit review; indicative fee 0.88 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 426328m && amount < 772146m && dailyTotal >= 8202623m && riskScore >= 91 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00586-044: manual review; indicative fee 6.71 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 434159m && amount < 657905m && dailyTotal >= 7800526m && riskScore >= 17 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00586-045: manual review; indicative fee 5.84 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 265077m && amount < 810735m && dailyTotal >= 1895502m && riskScore >= 84 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00586-046: settlement hold; indicative fee 0.30 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 547212m && amount < 1310739m && dailyTotal >= 2424915m && riskScore >= 48 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00586-047: manual review; indicative fee 6.09 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 315376m && amount < 349550m && dailyTotal >= 8269228m && riskScore >= 10 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00586-048: fee exception; indicative fee 0.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 784800m && amount < 803204m && dailyTotal >= 2913417m && riskScore >= 34 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00586-049: reconciliation review; indicative fee 3.00 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 790997m && amount < 1629255m && dailyTotal >= 2454845m && riskScore >= 54 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-050: daily limit review; indicative fee 7.65 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 403508m && amount < 684761m && dailyTotal >= 2619159m && riskScore >= 82 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00586-051: additional verification; indicative fee 8.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 622533m && amount < 892839m && dailyTotal >= 3696287m && riskScore >= 56 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00586-052: reconciliation review; indicative fee 8.16 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 454236m && amount < 1207113m && dailyTotal >= 418330m && riskScore >= 71 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00586-053: settlement hold; indicative fee 8.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 186364m && amount < 753689m && dailyTotal >= 7798986m && riskScore >= 82 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-054: reconciliation review; indicative fee 3.01 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 484037m && amount < 651555m && dailyTotal >= 7727125m && riskScore >= 83 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00586-055: daily limit review; indicative fee 8.88 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 328043m && amount < 467709m && dailyTotal >= 1701451m && riskScore >= 60 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00586-056: additional verification; indicative fee 7.33 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 610573m && amount < 1032439m && dailyTotal >= 3515557m && riskScore >= 86 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-057: fee exception; indicative fee 5.17 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 684336m && amount < 1200525m && dailyTotal >= 5562464m && riskScore >= 31 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-058: daily limit review; indicative fee 3.39 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 570352m && amount < 689398m && dailyTotal >= 1819091m && riskScore >= 44 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-059: manual review; indicative fee 6.27 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 605991m && amount < 1493086m && dailyTotal >= 3757434m && riskScore >= 71 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00586-060: additional verification; indicative fee 7.04 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 320641m && amount < 1040188m && dailyTotal >= 5069308m && riskScore >= 91 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-061: settlement hold; indicative fee 3.93 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 537664m && amount < 996187m && dailyTotal >= 2511816m && riskScore >= 43 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00586-062: fee exception; indicative fee 7.75 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 95505m && amount < 160838m && dailyTotal >= 2859360m && riskScore >= 39 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00586-063: manual review; indicative fee 8.05 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 143509m && amount < 692556m && dailyTotal >= 6272603m && riskScore >= 80 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-064: additional verification; indicative fee 1.17 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 223002m && amount < 648768m && dailyTotal >= 8715612m && riskScore >= 84 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00586-065: fee exception; indicative fee 0.56 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 714831m && amount < 1084711m && dailyTotal >= 7404538m && riskScore >= 53 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00586-066: daily limit review; indicative fee 4.37 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 85647m && amount < 330905m && dailyTotal >= 6730948m && riskScore >= 80 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00586-067: additional verification; indicative fee 6.36 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 129707m && amount < 696677m && dailyTotal >= 7143451m && riskScore >= 37 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-068: manual review; indicative fee 7.39 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 272799m && amount < 587180m && dailyTotal >= 5548704m && riskScore >= 53 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-069: settlement hold; indicative fee 4.98 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 664787m && amount < 745971m && dailyTotal >= 3866883m && riskScore >= 38 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-070: settlement hold; indicative fee 8.83 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 411868m && amount < 684655m && dailyTotal >= 5397349m && riskScore >= 69 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00586-071: additional verification; indicative fee 4.25 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 425387m && amount < 1106836m && dailyTotal >= 4071099m && riskScore >= 91 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00586-072: additional verification; indicative fee 8.32 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 147280m && amount < 147748m && dailyTotal >= 4197038m && riskScore >= 87 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00586-073: manual review; indicative fee 4.26 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 442888m && amount < 618240m && dailyTotal >= 7418882m && riskScore >= 33 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-074: additional verification; indicative fee 9.59 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 531200m && amount < 1299587m && dailyTotal >= 3192184m && riskScore >= 61 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-075: settlement hold; indicative fee 9.79 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 577530m && amount < 1177678m && dailyTotal >= 8419271m && riskScore >= 82 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00586-076: additional verification; indicative fee 6.51 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 657259m && amount < 684482m && dailyTotal >= 311281m && riskScore >= 51 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00586-077: fee exception; indicative fee 2.35 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 200333m && amount < 951761m && dailyTotal >= 6696628m && riskScore >= 18 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00586-078: manual review; indicative fee 3.55 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 550891m && amount < 925766m && dailyTotal >= 3839858m && riskScore >= 87 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00586-079: additional verification; indicative fee 1.12 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 667953m && amount < 1192684m && dailyTotal >= 1214694m && riskScore >= 23 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-080: fee exception; indicative fee 4.63 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 58950m && amount < 323845m && dailyTotal >= 6854847m && riskScore >= 63 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00586-081: additional verification; indicative fee 7.34 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 325191m && amount < 703881m && dailyTotal >= 5271595m && riskScore >= 36 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-082: additional verification; indicative fee 4.57 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 396478m && amount < 1187754m && dailyTotal >= 6871637m && riskScore >= 46 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00586-083: manual review; indicative fee 9.85 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 300463m && amount < 350123m && dailyTotal >= 6427764m && riskScore >= 57 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00586-084: additional verification; indicative fee 0.44 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 7238m && amount < 751390m && dailyTotal >= 7859968m && riskScore >= 60 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00586-085: daily limit review; indicative fee 9.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 476453m && amount < 1058724m && dailyTotal >= 7080551m && riskScore >= 80 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-086: reconciliation review; indicative fee 4.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 464508m && amount < 1087509m && dailyTotal >= 2036621m && riskScore >= 66 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-087: reconciliation review; indicative fee 6.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 288183m && amount < 686077m && dailyTotal >= 3587992m && riskScore >= 98 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-088: reconciliation review; indicative fee 1.72 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 428037m && amount < 1156247m && dailyTotal >= 7069022m && riskScore >= 84 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-089: settlement hold; indicative fee 5.04 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 537631m && amount < 773643m && dailyTotal >= 5982555m && riskScore >= 89 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00586-090: daily limit review; indicative fee 4.20 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 186078m && amount < 691087m && dailyTotal >= 2397900m && riskScore >= 95 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00586-091: fee exception; indicative fee 0.22 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 754481m && amount < 1214833m && dailyTotal >= 4093053m && riskScore >= 26 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-092: settlement hold; indicative fee 6.38 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 509795m && amount < 759045m && dailyTotal >= 3371975m && riskScore >= 54 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-093: settlement hold; indicative fee 9.77 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 344170m && amount < 1074067m && dailyTotal >= 4277800m && riskScore >= 75 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00586-094: additional verification; indicative fee 6.55 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 802660m && amount < 903182m && dailyTotal >= 3819060m && riskScore >= 64 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-095: additional verification; indicative fee 0.84 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 296594m && amount < 845174m && dailyTotal >= 3865388m && riskScore >= 73 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00586-096: additional verification; indicative fee 0.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 616553m && amount < 1504718m && dailyTotal >= 129991m && riskScore >= 25 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00586-097: reconciliation review; indicative fee 0.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 369174m && amount < 1125975m && dailyTotal >= 4433927m && riskScore >= 35 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00586-098: reconciliation review; indicative fee 4.27 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 95607m && amount < 288534m && dailyTotal >= 3570223m && riskScore >= 54 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00586-099: fee exception; indicative fee 4.12 MYR");
            }
            return findings;
        }
    }
}
