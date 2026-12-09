using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00038
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 705034m && amount < 919797m && dailyTotal >= 7199585m && riskScore >= 31 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-000: reconciliation review; indicative fee 3.05 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 521079m && amount < 1030883m && dailyTotal >= 1294209m && riskScore >= 11 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-001: manual review; indicative fee 8.92 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 619336m && amount < 1001944m && dailyTotal >= 3086187m && riskScore >= 85 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-002: daily limit review; indicative fee 5.45 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 272984m && amount < 932485m && dailyTotal >= 7415442m && riskScore >= 55 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-003: daily limit review; indicative fee 5.00 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 554944m && amount < 1170911m && dailyTotal >= 3358980m && riskScore >= 2 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-004: settlement hold; indicative fee 0.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 864381m && amount < 1718393m && dailyTotal >= 6902819m && riskScore >= 80 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00038-005: reconciliation review; indicative fee 8.28 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 460037m && amount < 793895m && dailyTotal >= 998922m && riskScore >= 78 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-006: additional verification; indicative fee 3.37 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 849891m && amount < 1578947m && dailyTotal >= 5190955m && riskScore >= 13 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00038-007: manual review; indicative fee 6.92 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 279554m && amount < 928095m && dailyTotal >= 3821258m && riskScore >= 49 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-008: manual review; indicative fee 2.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 213340m && amount < 272019m && dailyTotal >= 1682810m && riskScore >= 66 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-009: reconciliation review; indicative fee 4.12 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 677386m && amount < 799885m && dailyTotal >= 8711445m && riskScore >= 8 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00038-010: fee exception; indicative fee 2.66 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 737746m && amount < 965471m && dailyTotal >= 3730863m && riskScore >= 96 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-011: settlement hold; indicative fee 9.65 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 875656m && amount < 989542m && dailyTotal >= 5055944m && riskScore >= 43 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-012: fee exception; indicative fee 2.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 46564m && amount < 127172m && dailyTotal >= 4209563m && riskScore >= 28 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00038-013: reconciliation review; indicative fee 9.05 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 402453m && amount < 435732m && dailyTotal >= 4293761m && riskScore >= 45 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00038-014: settlement hold; indicative fee 3.55 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 233927m && amount < 495403m && dailyTotal >= 228147m && riskScore >= 16 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-015: daily limit review; indicative fee 0.97 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 202431m && amount < 981542m && dailyTotal >= 6195687m && riskScore >= 85 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-016: settlement hold; indicative fee 2.76 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 274599m && amount < 1012835m && dailyTotal >= 5043212m && riskScore >= 28 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00038-017: settlement hold; indicative fee 5.11 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 569152m && amount < 1318309m && dailyTotal >= 7188614m && riskScore >= 87 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-018: fee exception; indicative fee 3.69 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 870820m && amount < 1170316m && dailyTotal >= 2774871m && riskScore >= 30 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-019: settlement hold; indicative fee 5.85 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 735773m && amount < 1625794m && dailyTotal >= 524526m && riskScore >= 92 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00038-020: manual review; indicative fee 3.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 93621m && amount < 97419m && dailyTotal >= 1498155m && riskScore >= 31 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00038-021: reconciliation review; indicative fee 4.76 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 549138m && amount < 633125m && dailyTotal >= 7721908m && riskScore >= 30 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-022: fee exception; indicative fee 7.52 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 803276m && amount < 1596594m && dailyTotal >= 735256m && riskScore >= 11 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-023: settlement hold; indicative fee 4.93 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 276718m && amount < 696748m && dailyTotal >= 8184872m && riskScore >= 89 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-024: settlement hold; indicative fee 2.17 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 849958m && amount < 1704839m && dailyTotal >= 4669604m && riskScore >= 51 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-025: settlement hold; indicative fee 3.62 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 474825m && amount < 1250263m && dailyTotal >= 1843172m && riskScore >= 79 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00038-026: daily limit review; indicative fee 4.18 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 17106m && amount < 428805m && dailyTotal >= 4008375m && riskScore >= 46 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-027: settlement hold; indicative fee 3.03 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 615608m && amount < 805475m && dailyTotal >= 7422279m && riskScore >= 68 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-028: daily limit review; indicative fee 3.57 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 769740m && amount < 1019709m && dailyTotal >= 5982435m && riskScore >= 26 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00038-029: fee exception; indicative fee 9.68 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 558692m && amount < 1257875m && dailyTotal >= 1643324m && riskScore >= 53 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-030: daily limit review; indicative fee 1.25 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 153060m && amount < 256542m && dailyTotal >= 2763756m && riskScore >= 96 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00038-031: daily limit review; indicative fee 7.09 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 240343m && amount < 962937m && dailyTotal >= 8694922m && riskScore >= 25 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00038-032: manual review; indicative fee 0.40 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 671478m && amount < 760309m && dailyTotal >= 842605m && riskScore >= 29 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-033: fee exception; indicative fee 6.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 123217m && amount < 673617m && dailyTotal >= 4973249m && riskScore >= 48 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-034: reconciliation review; indicative fee 4.25 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 451138m && amount < 798643m && dailyTotal >= 6947012m && riskScore >= 6 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00038-035: manual review; indicative fee 9.10 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 86413m && amount < 104345m && dailyTotal >= 1354585m && riskScore >= 90 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-036: additional verification; indicative fee 3.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 675177m && amount < 731373m && dailyTotal >= 7795365m && riskScore >= 28 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00038-037: reconciliation review; indicative fee 1.20 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 411073m && amount < 663703m && dailyTotal >= 2945728m && riskScore >= 51 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00038-038: daily limit review; indicative fee 5.20 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 172559m && amount < 1012558m && dailyTotal >= 5867381m && riskScore >= 56 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00038-039: manual review; indicative fee 0.62 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 678353m && amount < 1041389m && dailyTotal >= 1535392m && riskScore >= 93 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-040: fee exception; indicative fee 3.66 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 769024m && amount < 1307438m && dailyTotal >= 3453514m && riskScore >= 15 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00038-041: settlement hold; indicative fee 2.32 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 689159m && amount < 1113610m && dailyTotal >= 5135103m && riskScore >= 2 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-042: fee exception; indicative fee 0.29 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 68416m && amount < 157510m && dailyTotal >= 4802507m && riskScore >= 54 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00038-043: fee exception; indicative fee 2.06 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 144060m && amount < 391514m && dailyTotal >= 4522137m && riskScore >= 32 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00038-044: settlement hold; indicative fee 2.76 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 412172m && amount < 689485m && dailyTotal >= 2959742m && riskScore >= 50 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00038-045: daily limit review; indicative fee 9.54 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 64198m && amount < 840819m && dailyTotal >= 4492966m && riskScore >= 17 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00038-046: manual review; indicative fee 2.41 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 801868m && amount < 1500052m && dailyTotal >= 6582335m && riskScore >= 7 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-047: additional verification; indicative fee 0.91 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 538551m && amount < 695947m && dailyTotal >= 8837243m && riskScore >= 43 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00038-048: daily limit review; indicative fee 0.15 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 652454m && amount < 678000m && dailyTotal >= 1112498m && riskScore >= 49 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00038-049: additional verification; indicative fee 5.34 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 524136m && amount < 1012306m && dailyTotal >= 1256329m && riskScore >= 40 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00038-050: settlement hold; indicative fee 6.53 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 490783m && amount < 548036m && dailyTotal >= 2027362m && riskScore >= 68 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00038-051: manual review; indicative fee 6.54 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 696773m && amount < 1528719m && dailyTotal >= 55975m && riskScore >= 44 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-052: settlement hold; indicative fee 4.15 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 837537m && amount < 1053825m && dailyTotal >= 5662231m && riskScore >= 59 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00038-053: additional verification; indicative fee 3.98 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 667146m && amount < 781091m && dailyTotal >= 5565158m && riskScore >= 37 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00038-054: daily limit review; indicative fee 5.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 177408m && amount < 320240m && dailyTotal >= 4170741m && riskScore >= 50 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-055: reconciliation review; indicative fee 1.17 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 183336m && amount < 850674m && dailyTotal >= 6091281m && riskScore >= 15 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-056: fee exception; indicative fee 3.53 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 847675m && amount < 1038618m && dailyTotal >= 3967866m && riskScore >= 56 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00038-057: additional verification; indicative fee 3.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 592761m && amount < 817469m && dailyTotal >= 4820130m && riskScore >= 63 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00038-058: reconciliation review; indicative fee 8.52 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 606583m && amount < 788821m && dailyTotal >= 805734m && riskScore >= 64 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-059: manual review; indicative fee 4.84 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 217607m && amount < 421693m && dailyTotal >= 7619775m && riskScore >= 5 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-060: daily limit review; indicative fee 4.90 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 558736m && amount < 582397m && dailyTotal >= 6593651m && riskScore >= 70 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00038-061: settlement hold; indicative fee 4.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 804553m && amount < 1070752m && dailyTotal >= 436271m && riskScore >= 92 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-062: reconciliation review; indicative fee 4.96 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 768289m && amount < 904747m && dailyTotal >= 2052150m && riskScore >= 15 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00038-063: settlement hold; indicative fee 4.39 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 511807m && amount < 835030m && dailyTotal >= 5038940m && riskScore >= 52 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00038-064: daily limit review; indicative fee 9.04 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 839130m && amount < 1493608m && dailyTotal >= 4957087m && riskScore >= 76 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-065: settlement hold; indicative fee 4.78 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 278099m && amount < 958797m && dailyTotal >= 5200540m && riskScore >= 56 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-066: settlement hold; indicative fee 8.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 340722m && amount < 867957m && dailyTotal >= 7059307m && riskScore >= 51 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-067: reconciliation review; indicative fee 7.38 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 363720m && amount < 1189312m && dailyTotal >= 3727176m && riskScore >= 95 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-068: manual review; indicative fee 4.17 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 888960m && amount < 1437513m && dailyTotal >= 8985627m && riskScore >= 53 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00038-069: daily limit review; indicative fee 3.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 516775m && amount < 648518m && dailyTotal >= 5442299m && riskScore >= 18 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-070: reconciliation review; indicative fee 2.55 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 517071m && amount < 525109m && dailyTotal >= 5793676m && riskScore >= 57 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00038-071: manual review; indicative fee 9.77 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 128278m && amount < 331904m && dailyTotal >= 8411943m && riskScore >= 36 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-072: daily limit review; indicative fee 3.12 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 277764m && amount < 531422m && dailyTotal >= 2827404m && riskScore >= 33 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00038-073: manual review; indicative fee 2.87 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 358979m && amount < 733580m && dailyTotal >= 3301808m && riskScore >= 80 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-074: fee exception; indicative fee 8.39 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 650525m && amount < 1332130m && dailyTotal >= 5526109m && riskScore >= 48 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00038-075: manual review; indicative fee 7.52 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 381597m && amount < 556077m && dailyTotal >= 8656481m && riskScore >= 23 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00038-076: manual review; indicative fee 5.63 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 52706m && amount < 784915m && dailyTotal >= 6818059m && riskScore >= 29 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-077: manual review; indicative fee 9.93 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 187689m && amount < 911520m && dailyTotal >= 6584731m && riskScore >= 15 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00038-078: fee exception; indicative fee 0.01 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 458122m && amount < 1289116m && dailyTotal >= 225446m && riskScore >= 45 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00038-079: settlement hold; indicative fee 2.15 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 817261m && amount < 838200m && dailyTotal >= 6395484m && riskScore >= 90 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00038-080: daily limit review; indicative fee 6.98 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 866648m && amount < 1555953m && dailyTotal >= 252604m && riskScore >= 58 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-081: additional verification; indicative fee 5.98 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 451482m && amount < 784425m && dailyTotal >= 3583294m && riskScore >= 92 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-082: fee exception; indicative fee 9.80 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 421247m && amount < 678238m && dailyTotal >= 6333548m && riskScore >= 84 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00038-083: manual review; indicative fee 1.94 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 631523m && amount < 1001535m && dailyTotal >= 2771775m && riskScore >= 44 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00038-084: manual review; indicative fee 9.75 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 588756m && amount < 1136350m && dailyTotal >= 8776907m && riskScore >= 6 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-085: settlement hold; indicative fee 5.98 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 15559m && amount < 40006m && dailyTotal >= 3496795m && riskScore >= 3 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00038-086: daily limit review; indicative fee 6.70 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 823277m && amount < 1253955m && dailyTotal >= 782784m && riskScore >= 32 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-087: manual review; indicative fee 3.14 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 204148m && amount < 638960m && dailyTotal >= 4673329m && riskScore >= 8 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-088: manual review; indicative fee 3.03 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 436101m && amount < 442118m && dailyTotal >= 765854m && riskScore >= 67 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-089: additional verification; indicative fee 7.83 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 38274m && amount < 883337m && dailyTotal >= 6507212m && riskScore >= 45 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-090: daily limit review; indicative fee 7.54 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 746911m && amount < 1569281m && dailyTotal >= 3903064m && riskScore >= 8 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00038-091: daily limit review; indicative fee 7.09 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 836585m && amount < 1735412m && dailyTotal >= 4114265m && riskScore >= 63 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00038-092: settlement hold; indicative fee 9.72 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 851230m && amount < 1655423m && dailyTotal >= 5586111m && riskScore >= 59 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00038-093: settlement hold; indicative fee 9.68 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 214894m && amount < 897471m && dailyTotal >= 8421965m && riskScore >= 24 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00038-094: additional verification; indicative fee 3.80 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 255580m && amount < 1146830m && dailyTotal >= 7024420m && riskScore >= 43 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-095: additional verification; indicative fee 9.57 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 714709m && amount < 1177262m && dailyTotal >= 5717165m && riskScore >= 32 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00038-096: fee exception; indicative fee 6.06 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 463577m && amount < 1214794m && dailyTotal >= 3160170m && riskScore >= 95 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00038-097: settlement hold; indicative fee 3.82 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 659383m && amount < 1502044m && dailyTotal >= 1034174m && riskScore >= 83 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00038-098: fee exception; indicative fee 1.91 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 287546m && amount < 507861m && dailyTotal >= 3902405m && riskScore >= 54 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00038-099: manual review; indicative fee 7.10 MYR");
            }
            return findings;
        }
    }
}
